using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Siona.Docs.Models;
using Siona.Docs.Services;
using Siona.Docs.Utils;
using System.Text;

namespace Siona.Docs.Functions;

public class GenerateDocument
{
	private readonly ILogger<GenerateDocument> _logger;

	public GenerateDocument(ILogger<GenerateDocument> logger)
	{
		_logger = logger;
	}

	[Function("GenerateDocument")]
	public async Task<IActionResult> Run(
		[HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequest req)
	{
		_logger.LogInformation("C# HTTP trigger function processed a request.");

		// Validar Content-Type
		if (!req.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
		{
			_logger.LogWarning($"Invalid Content-Type: {req.ContentType}");
			return new BadRequestObjectResult("Content-Type must be application/json");
		}

		// Leer el request body de forma más robusta
		string requestBody;
		try
		{
			using var reader = new StreamReader(req.Body, Encoding.UTF8);
			requestBody = await reader.ReadToEndAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error reading request body: {ex.Message}");
			return new BadRequestObjectResult("Error reading request body");
		}

		if (string.IsNullOrWhiteSpace(requestBody))
		{
			return new BadRequestObjectResult("Request body is empty.");
		}

		// Deserializar con mejor manejo de errores
		DocumentRequest data;
		try
		{
			data = JsonConvert.DeserializeObject<DocumentRequest>(requestBody);
			if (data is null)
			{
				return new BadRequestObjectResult("Invalid request payload - deserialization returned null.");
			}
		}
		catch (JsonException ex)
		{
			_logger.LogError($"JSON deserialization error: {ex.Message}");
			return new BadRequestObjectResult($"Invalid JSON format: {ex.Message}");
		}

		// Validar que se especifique una plantilla
		if (string.IsNullOrWhiteSpace(data.tmpl))
		{
			return new BadRequestObjectResult("Template (tmpl) is required.");
		}

		try
		{
			// Obtener la plantilla apropiada
			var template = DocumentTemplateFactory.GetTemplate(data.tmpl);

			byte[] fileBytes = data.Fmt?.ToLowerInvariant() switch
			{
				"pdf" => template.GeneratePdf(data),
				"docx" or "word" => template.GenerateDocx(data),
				_ => throw new ArgumentException($"Unsupported format: {data.Fmt}")
			};

			if (fileBytes == null || fileBytes.Length == 0)
			{
				return new BadRequestObjectResult("Document generation failed - no content generated");
			}

			string fileName = $"report-{DateTime.Now:dd-MM-yyyy}.{data.Fmt}"
			;
			string blobUrl = await BlobUpload.UploadToBlobAsync(fileBytes, fileName, "bs-container-generated-documents");

			return new OkObjectResult(new { url = blobUrl });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error generating document.");
			return new StatusCodeResult(StatusCodes.Status500InternalServerError);
		}

	}
}