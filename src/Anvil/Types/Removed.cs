using System;

using Newtonsoft.Json;

// Members the API's schema has dropped, kept by hand so the generated types
// stay compatible within the current major. The generator rewrites
// Types/GraphQL, so they live here. Delete them at the next major, when the
// package validation baseline moves past them.
namespace Anvil.Types.GraphQL
{
    public partial class Tag
    {
        /// <summary>
        /// The tag's numeric id. The API no longer returns it; use <see cref="Eid"/>.
        /// </summary>
        [JsonProperty("id")]
        [Obsolete("The API no longer returns a tag's id; use Eid. This property is removed in the next major version.")]
        public int? Id { get; set; }
    }
}
