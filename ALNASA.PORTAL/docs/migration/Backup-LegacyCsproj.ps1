$backupDir = "docs/migration/legacy_452_csproj_backup"
if (-not (Test-Path $backupDir)) {
    New-Item -ItemType Directory -Force -Path $backupDir | Out-Null
}

Copy-Item "ALNASA.PORTAL.Common/ALNASA.PORTAL.Common.csproj" "$backupDir/" -Force
Copy-Item "ALNASA.PORTAL.BOL/ALNASA.PORTAL.BOL.csproj" "$backupDir/" -Force
Copy-Item "ALNASA.PORTAL.DAL/ALNASA.PORTAL.DAL.csproj" "$backupDir/" -Force
Copy-Item "ALNASA.PORTAL.BLL/ALNASA.PORTAL.BLL.csproj" "$backupDir/" -Force
Copy-Item "ALNASA.PORTAL.UI/ALNASA.PORTAL.UI.csproj" "$backupDir/" -Force
Copy-Item "ALNASA.PORTAL.sln" "$backupDir/" -Force

Write-Host "Backup completed to $backupDir"
