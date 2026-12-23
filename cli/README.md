# The trinepdf command: a walkthrough

`trinepdf` does the jobs of the TrinePDF library from a terminal, a script, a CI pipeline or an AI agent: create
PDFs from JSON, Markdown, HTML, images, text and barcodes; read text, tables, images, form fields and signatures out of
them; merge, split, rotate, number, watermark, optimise and protect them. Every command can answer in JSON.

## Install

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) or runtime.

```bash
dotnet tool install --global TrinePDF.Cli
trinepdf --help
trinepdf merge --help
```

To pin the version for everyone who works on a repository, install it as a local tool instead
(`dotnet new tool-manifest`, then `dotnet tool install TrinePDF.Cli`), and run it as `dotnet trinepdf`.

## Run the walkthrough

The walkthrough makes its own inputs, so it needs no PDF. From the root of this repository:

```bash
bash cli/walkthrough.sh
```

```powershell
pwsh cli/walkthrough.ps1
```

It writes everything to `cli/out`:

| Step | Commands | Makes |
|---|---|---|
| Create | `schema --example`, `compose`, `convert`, `barcode` | An invoice from a JSON definition, a PDF from [notes.md](notes.md), a QR code |
| Combine and mark | `merge`, `number-pages`, `watermark` | One pack with page numbers and a DRAFT watermark |
| Look inside | `inspect` (also as JSON), `text --order rows`, `tables`, `find` | The details of the pack, its text read line by line, its table as CSV |
| Pages | `split`, `extract`, `render` | One file per page, the first page alone, a PNG of it |
| Smaller and safer | `optimize`, `protect`, `unprotect` | A smaller copy, a password-protected copy, and that copy opened again |
| Compare | `compare` | What the watermark changed |

To run another build of the tool, set `TRINEPDF` to its path, or to a command such as `dotnet trinepdf`.

## In your own scripts

- **Exit codes** tell a script what happened: 0 is success, 1 means the document did not pass a check (or `find`
  found nothing, or `compare` found differences), 2 is a wrong option, 4 a missing or wrong password. The walkthrough
  shows how to tell 1 from a failure.
- **`--json`** gives one JSON object per run, with `ok`, `result` and `diagnostics`: the walkthrough reads the page
  count from it.
- **Passwords** are never typed on the command line: name an environment variable (`--password-env NAME`) or a file
  (`--password-file path`). The passwords in the walkthrough are made up.
- **`-`** reads a PDF from standard input or writes one to standard output, so commands can be piped together.

## Licence

Without a key every command works, and every PDF it creates carries an evaluation notice; the tool says so with a
`license.unlicensed` warning. Set `TRINEPDF_LICENSE_KEY` to the content of your licence file, or name the file with
`--license-file`. [Register at LicenseHub](https://licensehub.smithsoft.co.za/register) for a key.

The tool is covered by the TrinePDF licence at no extra charge. Converting HTML and Markdown (`convert`, and HTML or
Markdown sections in `compose`) needs the HTML and Markdown add-on for output without the notice.

## More

Every command and option, the JSON output, GitHub Actions and container use, and how to handle PDFs from other
people are in the *Command-line tool* guide of the documentation in
[LicenseHub](https://licensehub.smithsoft.co.za/register). `trinepdf <command> --help` shows the options of one
command.
