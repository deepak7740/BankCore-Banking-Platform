
using System.Globalization;
using BankCore.Application.Interfaces;
using BankCore.Application.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BankCore.Infrastructure.Services;

public class AccountStatementPdfService : IAccountStatementPdfService
{
	public AccountStatementPdfService()
	{
		QuestPDF.Settings.License = LicenseType.Community;
	}

	public Task<byte[]> GenerateStatementPdfAsync(
		AccountStatementResult statement)
	{
		var culture = new CultureInfo("en-IN");

		var pdf = Document.Create(document =>
		{
			document.Page(page =>
			{
				page.Size(PageSizes.A4);
				page.Margin(35);
				page.DefaultTextStyle(x => x.FontSize(10));

				page.Header().Column(column =>
				{
					column.Item()
						.Text("BANKCORE")
						.FontSize(24)
						.Bold()
						.FontColor(Colors.Blue.Darken2);

					column.Item()
						.Text("ACCOUNT STATEMENT")
						.FontSize(16)
						.Bold();

					column.Item()
						.PaddingTop(5)
						.LineHorizontal(1)
						.LineColor(Colors.Grey.Lighten1);
				});

				page.Content().PaddingVertical(20).Column(column =>
				{
					column.Spacing(12);

					column.Item().Text(
						$"Account Number: {statement.AccountNumber}");

					column.Item().Text(
						$"Statement Period: {statement.StartDate:dd-MMM-yyyy} to {statement.EndDate:dd-MMM-yyyy}");

					column.Item().Row(row =>
					{
						row.RelativeItem().Column(c =>
						{
							c.Item().Text("Opening Balance").FontColor(Colors.Grey.Darken1);
							c.Item().Text(statement.OpeningBalance.ToString("C", culture)).Bold();
						});

						row.RelativeItem().Column(c =>
						{
							c.Item().Text("Total Deposits").FontColor(Colors.Grey.Darken1);
							c.Item().Text(statement.TotalDeposits.ToString("C", culture)).Bold();
						});

						row.RelativeItem().Column(c =>
						{
							c.Item().Text("Total Withdrawals").FontColor(Colors.Grey.Darken1);
							c.Item().Text(statement.TotalWithdrawals.ToString("C", culture)).Bold();
						});
					});

					column.Item()
						.PaddingTop(10)
						.Text("TRANSACTION DETAILS")
						.Bold()
						.FontSize(12);

					column.Item().Table(table =>
					{
						table.ColumnsDefinition(columns =>
						{
							columns.RelativeColumn(2);
							columns.RelativeColumn(3);
							columns.RelativeColumn(2);
							columns.RelativeColumn(2);
						});

						table.Header(header =>
						{
							header.Cell().Element(HeaderStyle).Text("Date");
							header.Cell().Element(HeaderStyle).Text("Reference");
							header.Cell().Element(HeaderStyle).Text("Type");
							header.Cell().Element(HeaderStyle).AlignRight().Text("Amount");
						});

						foreach (var transaction in statement.Transactions)
						{
							var amount = transaction.Amount;

							var isIncoming = transaction.ToAccountId == statement.AccountId;

							var displayAmount = isIncoming
								? $"+{amount.ToString("C", culture)}"
								: $"-{amount.ToString("C", culture)}";

							table.Cell().Element(CellStyle)
								.Text(transaction.CreatedAtUtc.ToString("dd-MMM-yyyy"));

							table.Cell().Element(CellStyle)
								.Text(transaction.TransactionReference);

							table.Cell().Element(CellStyle)
								.Text(transaction.TransactionType);

							table.Cell().Element(CellStyle)
								.AlignRight()
								.Text(displayAmount);
						}
					});

					column.Item()
						.PaddingTop(15)
						.AlignRight()
						.Text($"Closing Balance: {statement.ClosingBalance.ToString("C", culture)}")
						.Bold()
						.FontSize(14);
				});

				page.Footer().AlignCenter().Text(text =>
				{
					text.Span("BankCore | Generated on ");
					text.Span(DateTime.UtcNow.ToString("dd-MMM-yyyy HH:mm"));
					text.Span(" UTC");
				});
			});
		}).GeneratePdf();

		return Task.FromResult(pdf);
	}

	private static IContainer HeaderStyle(IContainer container)
	{
		return container
			.Background(Colors.Blue.Darken2)
			.Padding(6)
			.DefaultTextStyle(x => x
				.FontColor(Colors.White)
				.Bold());
	}

	private static IContainer CellStyle(IContainer container)
	{
		return container
			.BorderBottom(1)
			.BorderColor(Colors.Grey.Lighten2)
			.Padding(6);
	}
}
