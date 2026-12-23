# Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
# A tour of the trinepdf command. It makes its own inputs, so no PDF is needed:
#   dotnet tool install --global TrinePDF.Cli
#   pwsh cli/walkthrough.ps1
# Everything is written to cli/out. Set $env:TRINEPDF to run another build of the tool, such as "dotnet trinepdf".
$ErrorActionPreference = 'Stop'
# A path to the tool, or a command such as "dotnet trinepdf".
$tool = @(if (-not $env:TRINEPDF) { 'trinepdf' } elseif (Test-Path $env:TRINEPDF) { $env:TRINEPDF } else { $env:TRINEPDF -split ' ' })
function Invoke-Tp {
    & $tool[0] @($tool | Select-Object -Skip 1) @args
    if ($LASTEXITCODE -ne 0) { throw "trinepdf $($args[0]) ended with exit code $LASTEXITCODE" }
}
function Write-Step($text) { Write-Host "`n== $text" }

$out = Join-Path $PSScriptRoot 'out'
Remove-Item $out -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory $out | Out-Null
Push-Location $out
try {
    Write-Step 'Create: a PDF from a JSON definition, Markdown and a QR code (no browser needed)'
    Invoke-Tp schema --example | Set-Content definition.json -Encoding utf8
    Invoke-Tp compose definition.json -o invoice.pdf
    Invoke-Tp convert (Join-Path $PSScriptRoot 'notes.md') -o notes.pdf --footer-text 'Page {page} of {pages}'
    Invoke-Tp barcode 'https://trinepdf.smithsoft.co.za/' -o qr.pdf

    Write-Step 'Combine and mark: merge, number the pages, add a watermark'
    Invoke-Tp merge invoice.pdf notes.pdf qr.pdf -o pack.pdf --title 'Sample pack'
    Invoke-Tp number-pages pack.pdf --footer-text 'Pack page {page} of {pages}' --align right -o numbered.pdf
    Invoke-Tp watermark numbered.pdf --text DRAFT -o draft.pdf

    Write-Step 'Look inside: details, text, tables, words'
    Invoke-Tp inspect draft.pdf
    $run = Invoke-Tp inspect draft.pdf --json | ConvertFrom-Json
    "The pack has $($run.result.pageCount) pages (read from the JSON output)."
    # --order rows reads a table line by line; the default reads column by column, as for a newspaper page.
    Invoke-Tp text notes.pdf --pages 1 --order rows
    Invoke-Tp tables notes.pdf --output-dir tables
    & $tool[0] @($tool | Select-Object -Skip 1) find draft.pdf 'February'
    if ($LASTEXITCODE -eq 0) { 'Found it.' } else { 'Not found (exit code 1).' }

    Write-Step 'Pages: split, take some out, draw one as an image'
    Invoke-Tp split draft.pdf --output-dir parts
    Invoke-Tp extract draft.pdf --pages 1 -o first-page.pdf
    Invoke-Tp render draft.pdf --pages 1 --output-dir images --dpi 100

    Write-Step 'Smaller and safer: optimise, protect with a password, take the protection off again'
    Invoke-Tp optimize draft.pdf -o small.pdf
    $env:SAMPLE_OPEN_PASSWORD = 'open-sesame'; $env:SAMPLE_OWNER_PASSWORD = 'owner-only'   # made-up passwords for the tour
    Invoke-Tp protect draft.pdf --user-password-env SAMPLE_OPEN_PASSWORD --owner-password-env SAMPLE_OWNER_PASSWORD --allow 'print,copy' -o protected.pdf
    Invoke-Tp unprotect protected.pdf --password-env SAMPLE_OWNER_PASSWORD -o unprotected.pdf

    Write-Step 'Compare: what did the watermark change? (exit code 1 means the files differ)'
    & $tool[0] @($tool | Select-Object -Skip 1) compare numbered.pdf draft.pdf --only text
    if ($LASTEXITCODE -eq 1) { 'They differ, as expected.' } elseif ($LASTEXITCODE -ne 0) { throw "compare failed: $LASTEXITCODE" }

    "`nDone. The files are in $out"
}
finally { Pop-Location }
