$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$temp = Join-Path ([IO.Path]::GetTempPath()) ('autoservice-'+[guid]::NewGuid()+'.json')
$base = 'http://127.0.0.1:5081/api/requests'
$proc = $null
try {
 dotnet build
 if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
 $proc = Start-Process dotnet -ArgumentList @('run','--no-build','--urls','http://127.0.0.1:5081','--DataPath',('"'+$temp+'"')) -PassThru
 for($i=0;$i -lt 40;$i++){try{Invoke-RestMethod $base | Out-Null; break}catch{Start-Sleep 1}}
 $body = @{title='Test repair';authorName='Test client';car='Lada';plate='TEST';cost=100;priority='Normal'}
 $item = Invoke-RestMethod $base -Method Post -ContentType 'application/json' -Body ($body|ConvertTo-Json)
 $url = "$base/$($item.id)"
 $body.cost=250
 Invoke-RestMethod $url -Method Put -ContentType 'application/json' -Body ($body|ConvertTo-Json) | Out-Null
 Invoke-RestMethod "$url/status" -Method Put -ContentType 'application/json' -Body '{"status":"Done"}' | Out-Null
 $updated=Invoke-RestMethod $url
 if($updated.cost -ne 250 -or $updated.status -ne 'Done'){throw 'Update failed'}
 $saved=Get-Content $temp -Raw|ConvertFrom-Json
 if($saved[0].status -ne 'Done'){throw 'Persistence failed'}
 Invoke-RestMethod $url -Method Delete | Out-Null
 if(@(Invoke-RestMethod $base).Count -ne 0){throw 'Delete failed'}
 Write-Host 'PASS: create, read, update, status, JSON persistence, delete'
} finally {if($proc){taskkill /PID $proc.Id /T /F | Out-Null}; Remove-Item $temp -ErrorAction SilentlyContinue}
