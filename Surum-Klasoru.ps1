# Run from the parent project folder after packaging / Paketleme sonrasi ust klasorden calistirin.
[CmdletBinding(SupportsShouldProcess=$true)]
param()
$ErrorActionPreference='Stop'
$homeDir=(Resolve-Path -LiteralPath $PSScriptRoot).Path
$index=Join-Path $homeDir 'BASLA.md'
$doc=[IO.File]::ReadAllText($index)
if($doc -notmatch '(?m)^\| (Puffy-(?:Gelistirme|\d+\.\d+\.\d+(?:-RC\d+)?)) \| (\d+\.\d+\.\d+)( RC\d+)? '){throw 'Check BASLA.md'}
$current=$Matches[1]
$old=$Matches[2]
$oldLabel=$old+$Matches[3]
$src=Join-Path $homeDir $current
if((Resolve-Path -LiteralPath $src).Path -cne $src -or ((Get-Item -LiteralPath $src).Attributes -band [IO.FileAttributes]::ReparsePoint)){throw 'Unexpected project path'}
$info=[IO.File]::ReadAllText((Join-Path $src 'Kaynak\Surum.cs'))
if($info -notmatch 'const string No = "(\d+\.\d+\.\d+)";'){throw 'Version error'}
$version=$Matches[1]
$label=$version
if($info -match 'const string Title = No \+ " (RC\d+)";'){$label+=' '+$Matches[1]}
$name='Puffy-'+$label.Replace(' ','-')
$target=Join-Path $homeDir $name
if($src -eq $target){Write-Output $name;return}
if(Test-Path -LiteralPath $target){throw 'Destination exists'}
foreach($item in @('Puffy.exe',"Puffy-Kurulum-$version.exe")){
 $file=Join-Path $src $item
 if([Reflection.AssemblyName]::GetAssemblyName($file).Version.ToString(3) -ne $version){throw $item}
}
if(!(Test-Path -LiteralPath (Join-Path $src "Dagitim\$name.zip") -PathType Leaf)){throw 'Build ZIP first'}
if(!$PSCmdlet.ShouldProcess($src,"Rename to $name and update BASLA.md")){return}
$oldZip='Puffy-'+$oldLabel.Replace(' ','-')+'.zip'
$newDoc=$doc.Replace($oldZip,"$name.zip").Replace($current,$name).Replace($oldLabel,$label).Replace("Puffy-Durum-$old.md","Puffy-Durum-$version.md")
$tmp=Join-Path $homeDir ([guid]::NewGuid().ToString('N')+'.tmp')
try{
 [IO.File]::WriteAllText($tmp,$newDoc,[Text.UTF8Encoding]::new($false))
 Rename-Item -LiteralPath $src -NewName $name
 try{[IO.File]::Replace($tmp,$index,[System.Management.Automation.Language.NullString]::Value)}
 catch{Rename-Item -LiteralPath $target -NewName $current;throw}
 Write-Output $name
}finally{if(Test-Path -LiteralPath $tmp){Remove-Item -LiteralPath $tmp}}
