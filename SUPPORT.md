# Getting help with TrinePDF

## Where to ask

| You have | Go to |
|---|---|
| A bug: TrinePDF does something wrong | [A bug report](../../issues/new?template=bug_report.yml) in this repository |
| A question: how do I do something | [A question](../../issues/new?template=question.yml) in this repository |
| A feature you need | [A feature request](../../issues/new?template=feature_request.yml) in this repository |
| An open question, an idea, or something you built with TrinePDF | [Discussions](../../discussions) |
| How a feature works in full: every option, its limits, the API reference | The documentation in [LicenseHub](https://licensehub.smithsoft.co.za/register) (register, then sign in) |
| A question about your licence, key, trial or invoice | [LicenseHub](https://licensehub.smithsoft.co.za/) (sign in, then Support) |
| A security problem | See [SECURITY.md](SECURITY.md). Not a public issue. |
| Anything you can't share in public | The support address on the [website](https://trinepdf.smithsoft.co.za/) |

Search the [open and closed issues](../../issues?q=is%3Aissue) first: your question may already have an answer.

## A bug report that gets a fast answer

1. **The versions:** the TrinePDF packages you use and their versions (or `trinepdf --version` for the command-line
   tool), your .NET version and your operating system.
2. **The smallest code that shows it.** Start from one of the [examples](examples) if you can, and cut away
   everything that is not needed. Code we can paste and run is worth more than a description. For the command-line
   tool, the command line and its output, with `--json` if you can.
3. **What you got and what you expected.** The exception with its stack trace, or the PDF and a line saying what is
   wrong in it and in which viewer you looked.
4. **If a file is involved** (a font, an image, a PDF you open), attach it if you may share it. If you may not, say
   so and we will arrange a private way.

## What not to post

Issues here are public. Leave out:

- licence keys and licence files;
- customer documents, and PDFs with real names, addresses or account details in them;
- passwords, certificates and private keys (use made-up ones in sample code).

If something of that kind was posted by mistake, say so in the issue and we will remove it.

## What happens next

A maintainer reads each new issue, labels it and answers in the issue. A bug we can reproduce is fixed in a coming
release and the issue is closed with the version that carries the fix. If we need more from you we ask in the issue;
an issue with no answer to such a question may be closed, and can be opened again when you have the details.
