#!/usr/bin/env bash
# Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
# A tour of the trinepdf command. It makes its own inputs, so no PDF is needed:
#   dotnet tool install --global TrinePDF.Cli
#   bash cli/walkthrough.sh
# Everything is written to cli/out. Set TRINEPDF to run another build of the tool, such as "dotnet trinepdf".
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
# A path to the tool, or a command such as "dotnet trinepdf".
if [ -e "${TRINEPDF:-}" ]; then tp=("$TRINEPDF"); else read -r -a tp <<< "${TRINEPDF:-trinepdf}"; fi
out="$here/out"
rm -rf "$out" && mkdir -p "$out" && cd "$out"
step() { printf '\n== %s\n' "$*"; }

step "Create: a PDF from a JSON definition, Markdown and a QR code (no browser needed)"
"${tp[@]}" schema --example > definition.json
"${tp[@]}" compose definition.json -o invoice.pdf
"${tp[@]}" convert "$here/notes.md" -o notes.pdf --footer-text "Page {page} of {pages}"
"${tp[@]}" barcode "https://trinepdf.smithsoft.co.za/" -o qr.pdf

step "Combine and mark: merge, number the pages, add a watermark"
"${tp[@]}" merge invoice.pdf notes.pdf qr.pdf -o pack.pdf --title "Sample pack"
"${tp[@]}" number-pages pack.pdf --footer-text "Pack page {page} of {pages}" --align right -o numbered.pdf
"${tp[@]}" watermark numbered.pdf --text DRAFT -o draft.pdf

step "Look inside: details, text, tables, words"
"${tp[@]}" inspect draft.pdf
pages=$("${tp[@]}" inspect draft.pdf --json | sed -n 's/.*"pageCount": *\([0-9]*\).*/\1/p' | head -n 1)
echo "The pack has $pages pages (read from the JSON output)."
# --order rows reads a table line by line; the default reads column by column, as for a newspaper page.
"${tp[@]}" text notes.pdf --pages 1 --order rows
"${tp[@]}" tables notes.pdf --output-dir tables
if "${tp[@]}" find draft.pdf "February"; then echo "Found it."; else echo "Not found (exit code 1)."; fi

step "Pages: split, take some out, draw one as an image"
"${tp[@]}" split draft.pdf --output-dir parts
"${tp[@]}" extract draft.pdf --pages 1 -o first-page.pdf
"${tp[@]}" render draft.pdf --pages 1 --output-dir images --dpi 100

step "Smaller and safer: optimise, protect with a password, take the protection off again"
"${tp[@]}" optimize draft.pdf -o small.pdf
export SAMPLE_OPEN_PASSWORD=open-sesame SAMPLE_OWNER_PASSWORD=owner-only   # made-up passwords for the tour
"${tp[@]}" protect draft.pdf --user-password-env SAMPLE_OPEN_PASSWORD --owner-password-env SAMPLE_OWNER_PASSWORD \
  --allow print,copy -o protected.pdf
"${tp[@]}" unprotect protected.pdf --password-env SAMPLE_OWNER_PASSWORD -o unprotected.pdf

step "Compare: what did the watermark change? (exit code 1 means the files differ)"
"${tp[@]}" compare numbered.pdf draft.pdf --only text || echo "They differ, as expected."

printf '\nDone. The files are in %s\n' "$out"
