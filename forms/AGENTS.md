---
name: forms
description: C# examples for forms using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - forms

> **Forms** in PDF using C# / .NET -- **202** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **forms** category.
This folder contains standalone C# examples for forms operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **forms**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (202/202 files) ← category-specific
- `using Aspose.Pdf.Forms;` (175/202 files) ← category-specific
- `using Aspose.Pdf.Annotations;` (22/202 files)
- `using Aspose.Pdf.Text;` (18/202 files)
- `using System;` (202/202 files)
- `using System.IO;` (152/202 files)
- `using System.Collections.Generic;` (12/202 files)
- `using System.Text.Json;` (12/202 files)
- `using System.Drawing;` (8/202 files)
- `using System.Linq;` (8/202 files)
- `using System.Security.Cryptography;` (4/202 files)
- `using System.Security.Cryptography.X509Certificates;` (4/202 files)
- `using System.Xml.Linq;` (3/202 files)
- `using System.Text;` (2/202 files)

## Common Code Pattern

Most files follow this pattern:

```csharp
using (Document doc = new Document("input.pdf"))
{
    // ... operations ...
    doc.Save("output.pdf");
}
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [add-address-textbox-form-field](./add-address-textbox-form-field.cs) | Add TextBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Demonstrates creating a PDF document, adding a TextBox form field named 'Address' with a tooltip ... |
| [add-address-textbox-form-field__v2](./add-address-textbox-form-field__v2.cs) | Add Address TextBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a new PDF, add a TextBox form field named 'Address' with a tooltip and... |
| [add-agree-disagree-checkboxes](./add-agree-disagree-checkboxes.cs) | Add Agree/Disagree Checkboxes to a PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, add two checkbox form fields (Agree and Disagree), pre‑check th... |
| [add-and-sign-pdf-signature-field](./add-and-sign-pdf-signature-field.cs) | Add and Sign a Signature Field in PDF | `Document`, `Page`, `SignatureField` | The example creates a PDF document, adds a signature field named 'Contract', sets a tooltip, conf... |
| [add-button-field-first-page-action](./add-button-field-first-page-action.cs) | Add a Button Field with First Page GoTo Action to PDF | `Document`, `ButtonField`, `Border` | Loads an existing PDF, creates a button form field named "First", sets its border and color, assi... |
| [add-captioned-radio-button-to-pdf](./add-captioned-radio-button-to-pdf.cs) | Add Captioned Radio Button to PDF Form | `Document`, `Page`, `Rectangle` | Demonstrates creating a PDF, adding a radio button option with a visible caption using its widget... |
| [add-checkbox-fields-to-pdf](./add-checkbox-fields-to-pdf.cs) | Add Checkbox Fields to PDF and Set Default Selection | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, add multiple checkbox form fields with labels, set one checkbox... |
| [add-checked-checkbox-to-pdf](./add-checked-checkbox-to-pdf.cs) | Add a Checked Checkbox Form Field to a PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a new PDF document, add a checkbox form field named 'Subscribe', set i... |
| [add-combobox-form-field-to-pdf](./add-combobox-form-field-to-pdf.cs) | Add ComboBox Form Field to PDF | `Document`, `Rectangle`, `ComboBoxField` | Demonstrates how to create a PDF, insert a ComboBox form field named 'Department' with options, p... |
| [add-combobox-to-pdf](./add-combobox-to-pdf.cs) | Add ComboBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, add a ComboBox form field with region options, set a d... |
| [add-country-combobox-to-pdf](./add-country-combobox-to-pdf.cs) | Add Country ComboBox to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, place a ComboBox form field named "Country" on a page,... |
| [add-country-combobox-to-pdf__v2](./add-country-combobox-to-pdf__v2.cs) | Add Country ComboBox to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, add a ComboBox form field with country options, set a ... |
| [add-currency-combobox-to-pdf](./add-currency-combobox-to-pdf.cs) | Add Currency ComboBox to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, add a ComboBox form field with currency options, set a... |
| [add-date-textbox-field-to-pdf](./add-date-textbox-field-to-pdf.cs) | Add Date TextBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a new PDF, add a TextBox form field named "Date" with a tooltip, set i... |
| [add-department-combobox-to-pdf](./add-department-combobox-to-pdf.cs) | Add Department ComboBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, add a ComboBox form field with predefined options, set... |
| [add-email-textbox-form-field](./add-email-textbox-form-field.cs) | Add Email TextBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Shows how to create a new PDF, insert a TextBox form field named 'Email' with a tooltip, and save... |
| [add-gender-radio-button-to-pdf](./add-gender-radio-button-to-pdf.cs) | Add Gender Radio Button Field to PDF | `Document`, `Page`, `RadioButtonField` | Demonstrates how to create a new PDF document, add a radio button group for gender selection with... |
| [add-language-combobox-to-pdf](./add-language-combobox-to-pdf.cs) | Add Language ComboBox to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, add a ComboBox form field named 'Language' with Englis... |
| [add-language-combobox-to-pdf__v2](./add-language-combobox-to-pdf__v2.cs) | Add Language ComboBox to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, insert a ComboBox form field with language options, se... |
| [add-language-combobox-to-pdf__v3](./add-language-combobox-to-pdf__v3.cs) | Add Language ComboBox to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF document, add a ComboBox form field named 'Language' with Englis... |
| [add-listbox-form-field-to-pdf__v10](./add-listbox-form-field-to-pdf__v10.cs) | Add ListBox Form Field to PDF and Preselect an Item | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, insert a ListBox form field with options, set a default selecte... |
| [add-listbox-form-field-to-pdf__v6](./add-listbox-form-field-to-pdf__v6.cs) | Add ListBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Shows how to create a new PDF, insert a ListBox form field named "Colors" with the options Red, G... |
| [add-listbox-form-field-to-pdf__v7](./add-listbox-form-field-to-pdf__v7.cs) | Add ListBox Form Field to PDF and Set Selected Item | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, add a ListBox form field with multiple language options, select... |
| [add-listbox-form-field-to-pdf__v8](./add-listbox-form-field-to-pdf__v8.cs) | Add ListBox Form Field to PDF | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, add a ListBox form field with options, select an item, and save... |
| [add-listbox-form-field-to-pdf__v9](./add-listbox-form-field-to-pdf__v9.cs) | Add ListBox Form Field to PDF and Set Default Selection | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, add a ListBox form field with items, select the first item, and... |
| [add-listbox-to-pdf-form__v2](./add-listbox-to-pdf-form__v2.cs) | Add ListBox to PDF Form | `Document`, `Page`, `Rectangle` | Shows how to create a PDF, insert a ListBox form field with options, set a default selection, and... |
| [add-listbox-to-pdf-select-item](./add-listbox-to-pdf-select-item.cs) | Add ListBox Form Field to PDF and Preselect an Option | `Document`, `Page`, `Rectangle` | Creates a new PDF, adds a ListBox form field named 'Departments' with three options, selects the ... |
| [add-listbox-to-pdf-select-role](./add-listbox-to-pdf-select-role.cs) | Add ListBox Form Field to PDF and Preselect a Role | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, add a ListBox form field with role options, set the default sel... |
| [add-listbox-to-pdf](./add-listbox-to-pdf.cs) | Add ListBox Form Field to PDF and Select an Item | `Document`, `Page`, `Rectangle` | Demonstrates how to create a PDF, insert a ListBox form field with options, set a selected entry,... |
| [add-phone-textbox-form-field](./add-phone-textbox-form-field.cs) | Add Phone TextBox Form Field to PDF | `Document`, `Add`, `Rectangle` | Demonstrates how to create a PDF document, add a TextBox form field named 'Phone' with a tooltip ... |
| ... | | | *and 172 more files* |

## Category Statistics
- Total examples: 202

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Document.Save`
- `Aspose.Pdf.Facades.Form`
- `Aspose.Pdf.Facades.Form.IsRequiredField`
- `Aspose.Pdf.Facades.FormEditor`
- `Aspose.Pdf.Form`
- `Aspose.Pdf.Form.Delete`
- `Aspose.Pdf.Forms.ComboBoxField`
- `Aspose.Pdf.Forms.ComboBoxField.AddOption`
- `Aspose.Pdf.Forms.Field`
- `Aspose.Pdf.Forms.Form`
- `Aspose.Pdf.Forms.Form.Add`
- `Aspose.Pdf.Forms.FormType`
- `Aspose.Pdf.Forms.TextBoxField`
- `Aspose.Pdf.Page`

### Rules
- Bind a PDF document to a FormEditor using BindPdf({input_pdf}) before performing any form modifications.
- Assign a submit URL to a button field with SetSubmitUrl({field_name}, {url}), where {field_name} is the name of the button and {url} is the target URL.
- Persist the changes by calling Save({output_pdf}) after all form updates are completed.
- Load a PDF document: Document {doc} = new Document({input_pdf});
- Set a tooltip for a form field: (({doc}.Form[{field_name}] as Field).AlternateName = {tooltip_text});

### Warnings
- SetSubmitUrl only works for button fields that are configured as submit buttons; applying it to other field types will have no effect.
- AlternateName is used as the tooltip; its visibility depends on the PDF viewer.
- The field must be cast to Aspose.Pdf.Forms.Field to access the AlternateName property.
- Arabic text may require a font that supports Arabic glyphs; the example does not explicitly set a font, which could affect rendering in some viewers.
- Page indexing in Aspose.Pdf is 1‑based; ensure the page exists before referencing it.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for forms patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-03 | Run: `20261203_084244_a8fb99`
<!-- AUTOGENERATED:END -->
