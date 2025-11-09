using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cosmos
{
    public static class CosmosConstants
    {
        // Read sensitive values from environment variables at runtime.
        // Set COSMOS_ENDPOINT and COSMOS_KEY in your environment (or use user secrets / Key Vault).
        public static string EndpointUri => Environment.GetEnvironmentVariable("COSMOS_ENDPOINT") ?? string.Empty;

        /// <summary>
        /// Primary Key. Must be provided via the COSMOS_KEY environment variable.
        /// Do NOT store production keys in source control.
        /// </summary>
        public static string PrimaryKey => Environment.GetEnvironmentVariable("COSMOS_KEY") ?? string.Empty;

        // Optional helper to check configuration at startup.
        public static void EnsureConfigured()
        {
            if (string.IsNullOrEmpty(EndpointUri) || string.IsNullOrEmpty(PrimaryKey))
            {
                // For production we recommend throwing or failing fast.
                // For local development prefer the InMemory or JsonFile clients and set
                // PLANTSCHEDULER_USE_INMEMORY=true or use the JSON file store.
            }
        }
    }
}
