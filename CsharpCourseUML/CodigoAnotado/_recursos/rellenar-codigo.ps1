param(
  [string]$Paginas = 'D:\Archivos\HdeLeon\CsharpCourseUML\CodigoAnotado',
  [string]$Fuentes = 'D:\Archivos\HdeLeon\CsharpCourse\CsharpCourse'
)
# Copia el Program.cs real de cada proyecto dentro de su página anotada (marcador @@CODIGO@@).
Get-ChildItem $Paginas -Filter '*.html' | ForEach-Object {
  $html = Get-Content $_.FullName -Raw -Encoding UTF8
  if ($html -notmatch '@@CODIGO@@') { return }
  if ($html -notmatch 'data-fuente="([^"]+)"') { Write-Warning "$($_.Name): sin data-fuente"; return }
  $src = Join-Path $Fuentes $Matches[1]
  $code = (Get-Content $src -Raw -Encoding UTF8).TrimStart([char]0xFEFF)
  if ($code -match '</script') { Write-Warning "$($_.Name): el código contiene </script>"; return }
  $html = $html.Replace('@@CODIGO@@', $code)
  [IO.File]::WriteAllText($_.FullName, $html, [Text.UTF8Encoding]::new($false))
  "{0,-24} <- {1} ({2} líneas)" -f $_.Name, $Matches[1], ($code -split "`n").Count
}
