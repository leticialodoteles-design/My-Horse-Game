$ErrorActionPreference = 'Stop'
try {
    $project=(Read-Host 'Pasta raiz do projeto Unity (a que contem Assets)').Trim().Trim('"')
    if(-not (Test-Path -LiteralPath (Join-Path $project 'Assets') -PathType Container)){throw 'Pasta do projeto invalida.'}
    foreach($dep in @('Assets\Horse\Pelagens\Cavalo_Pelagens.fbx','Assets\Horse\Pelagens\Materiais\Pelagem_Tordilho2_Corpo.mat','Assets\Horse\Marcacoes\MarcacoesCavalo.cs','Assets\Horse\Personalizacao\MenuPersonalizacaoCavalo.cs','Assets\Horse\Personalizacao\PreviaCavaloPersonalizacao.cs')){
        if(-not (Test-Path -LiteralPath (Join-Path $project $dep))){throw "Dependencia ausente: $dep. Instale as sete pelagens, o menu F3 e a atualizacao de marcacoes primeiro."}
    }
    $entries=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Manifesto_Atualizacao.json') -Raw | ConvertFrom-Json
    function Hash($p){(Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash.ToLowerInvariant()}
    function Norm($p){
        $text=[System.IO.File]::ReadAllText($p).Replace("`r`n","`n")
        $sha=[System.Security.Cryptography.SHA256]::Create()
        try {([System.BitConverter]::ToString($sha.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($text)))).Replace('-','').ToLowerInvariant()}
        finally {$sha.Dispose()}
    }
    $plan=@()
    foreach($e in $entries){
        $src=Join-Path $PSScriptRoot $e.path;$dst=Join-Path $project $e.path
        if((Hash $src) -ne $e.new){throw "Arquivo do pacote alterado: $($e.path). Extraia o ZIP novamente."}
        $existe=Test-Path -LiteralPath $dst
        if($existe){
            $h=Hash $dst
            if($h -eq $e.new -or ($e.new_normalized -and (Norm $dst) -eq $e.new_normalized)){continue}
            if(-not $e.old -or ($h -ne $e.old -and (-not $e.old_normalized -or (Norm $dst) -ne $e.old_normalized))){
                throw "Arquivo diferente da versao anterior: $($e.path). Nada foi alterado. Preserve suas mudancas."
            }
        }elseif($e.old){throw "Arquivo anterior ausente: $($e.path)."}
        $plan += [PSCustomObject]@{src=$src;dst=$dst;old=$existe;rel=$e.path}
    }
    if($plan.Count -eq 0){Write-Host 'Atualizacao ja instalada.';exit 0}
    Write-Host 'Apenas dois scripts do menu podem ser atualizados, com backup; o FBX, o componente e as miniaturas de estilos sao novos.'
    if((Read-Host 'Feche o Unity. Confirmar instalacao? (S/N)') -notmatch '^[sS]$'){Write-Host 'Cancelado.';exit 0}
    $backup=Join-Path $project ('Backup_Estilos_'+(Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
    $done=@()
    try {
        foreach($item in $plan){
            if($item.old){
                $bak=Join-Path $backup $item.rel
                New-Item -ItemType Directory -Path (Split-Path -Parent $bak) -Force | Out-Null
                Copy-Item -LiteralPath $item.dst -Destination $bak
            }else{$bak=$null}
            $done += [PSCustomObject]@{dst=$item.dst;backup=$bak}
            New-Item -ItemType Directory -Path (Split-Path -Parent $item.dst) -Force | Out-Null
            Copy-Item -LiteralPath $item.src -Destination $item.dst -Force
        }
    }catch{
        foreach($item in $done){
            if($item.backup){Copy-Item -LiteralPath $item.backup -Destination $item.dst -Force}
            elseif(Test-Path -LiteralPath $item.dst){Remove-Item -LiteralPath $item.dst -Force}
        }
        throw
    }
    Write-Host 'Instalado. Siga LEIA-ME.txt no Unity.'
    if(Test-Path -LiteralPath $backup){Write-Host "Backup: $backup"}
}catch{Write-Host "ERRO: $($_.Exception.Message)" -ForegroundColor Red;exit 1}
