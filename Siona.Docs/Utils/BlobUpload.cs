using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;

namespace Siona.Docs.Utils
{
	public class BlobUpload
	{

		public static async Task<string> UploadToBlobAsync(byte[] fileBytes, string fileName, string containerName)
		{
			string connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
			var blobServiceClient = new BlobServiceClient(connectionString);
			var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
			await containerClient.CreateIfNotExistsAsync();

			var blobClient = containerClient.GetBlobClient(fileName);

			using (var stream = new MemoryStream(fileBytes))
			{
				await blobClient.UploadAsync(stream, overwrite: true);
			}

			// Generar SAS Token para acceso temporal
			var sasBuilder = new BlobSasBuilder
			{
				BlobContainerName = containerName,
				BlobName = fileName,
				Resource = "b",
				ExpiresOn = DateTimeOffset.UtcNow.AddDays(90) // URL válido por 90 dias
			};
			sasBuilder.SetPermissions(BlobSasPermissions.Read);

			var sasToken = sasBuilder.ToSasQueryParameters(new Azure.Storage.StorageSharedKeyCredential(
				blobServiceClient.AccountName,
				Environment.GetEnvironmentVariable("AzureStorageKey") // clave de la cuenta
			)).ToString();

			return $"{blobClient.Uri}?{sasToken}";
		}
	}

}
