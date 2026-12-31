$ErrorActionPreference = 'Stop'
try {
    $inputPath = Read-Host 'Pasta raiz do projeto Unity (a que contem Assets)'
    $project = $inputPath.Trim().Trim('"')
    if (-not (Test-Path -LiteralPath (Join-Path $project 'Assets') -PathType Container)) { throw 'Pasta do projeto invalida.' }
    $target = Join-Path $project 'Assets\Horse\Pelagens'
    $source = Join-Path $PSScriptRoot 'Unity\Assets\Horse\Pelagens'
    if (-not (Test-Path -LiteralPath (Join-Path $target 'Cavalo_Pelagens.fbx'))) { throw 'Instale primeiro o pacote das seis pelagens.' }
    $entries = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Manifesto_Atualizacao.json') -Raw | ConvertFrom-Json
    function Hash($path) { (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant() }
    function NormalizedHash($path) {
        $text = [System.IO.File]::ReadAllText($path).Replace("`r`n", "`n")
        $sha = [System.Security.Cryptography.SHA256]::Create()
        try { ([System.BitConverter]::ToString($sha.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($text)))).Replace('-', '').ToLowerInvariant() }
        finally { $sha.Dispose() }
    }
    $plan = @()
    foreach ($e in $entries) {
        $src = Join-Path $source $e.path
        $dst = Join-Path $target $e.path
        if ((Hash $src) -ne $e.new) { throw "Arquivo do pacote corrompido: $($e.path)" }
        $exists = Test-Path -LiteralPath $dst
        if ($exists) {
            $h = Hash $dst
            if ($h -eq $e.new -or ($e.new_normalized -and (NormalizedHash $dst) -eq $e.new_normalized)) { continue }
            if (-not $e.old -or ($h -ne $e.old -and (-not $e.old_normalized -or (NormalizedHash $dst) -ne $e.old_normalized))) {
                throw "Arquivo diferente do pacote anterior: $($e.path). Nada foi atualizado. Preserve sua versao e revise manualmente."
            }
        } elseif ($e.old) { throw "Script anterior ausente: $($e.path). Instale primeiro as seis pelagens." }
        $plan += [PSCustomObject]@{src=$src; dst=$dst; old=$exists; rel=$e.path}
    }
    if ($plan.Count -eq 0) { Write-Host 'Atualizacao ja instalada.'; exit 0 }
    Write-Host 'A atualizacao adiciona cinco assets e atualiza somente os dois scripts de pelagem; o FBX e seus outros scripts nao mudam.'
    if ((Read-Host 'Feche o Unity. Confirmar atualizacao? (S/N)') -notmatch '^[sS]$') { Write-Host 'Cancelado.'; exit 0 }
    $backup = Join-Path $project ('Backup_Pelagens_Tordilho2_' + (Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
    $done = @()
    try {
        foreach ($item in $plan) {
            if ($item.old) {
                $bak = Join-Path $backup $item.rel
                New-Item -ItemType Directory -Path (Split-Path -Parent $bak) -Force | Out-Null
                Copy-Item -LiteralPath $item.dst -Destination $bak
            } else { $bak = $null }
            $done += [PSCustomObject]@{dst=$item.dst; backup=$bak}
            New-Item -ItemType Directory -Path (Split-Path -Parent $item.dst) -Force | Out-Null
            Copy-Item -LiteralPath $item.src -Destination $item.dst -Force
        }
    } catch {
        foreach ($item in $done) {
            if ($item.backup) { Copy-Item -LiteralPath $item.backup -Destination $item.dst -Force }
            elseif (Test-Path -LiteralPath $item.dst) { Remove-Item -LiteralPath $item.dst -Force }
        }
        throw
    }
    Write-Host 'Pronto! Abra o Unity e siga LEIA-ME.txt.'
    if (Test-Path -LiteralPath $backup) { Write-Host "Backup dos scripts anteriores: $backup" }
} catch {
    Write-Host "ERRO: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
