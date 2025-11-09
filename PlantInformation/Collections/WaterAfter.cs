using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using JsonConstructorAttribute = Newtonsoft.Json.JsonConstructorAttribute;

namespace PlantInformation.Collections
{
    public class WaterAfter
    {
        [JsonConstructor]
        public WaterAfter(int jan, int feb, int mar, int apr, int may, int jun,
            int jul, int aug, int sep, int oct, int nov, int dec)
        {
            Jan = jan;
            Feb = feb;
            Mar = mar;
            Apr = apr;
            May = may;
            Jun = jun;
            Jul = jul;
            Aug = aug;
            Sep = sep;
            Oct = oct;
            Nov = nov;
            Dec = dec;
        }

        [JsonProperty(PropertyName = "jan")]
        private int Jan { get; }

        [JsonProperty(PropertyName = "feb")]
        private int Feb { get; }

        [JsonProperty(PropertyName = "mar")]
        private int Mar { get; }

        [JsonProperty(PropertyName = "apr")]
        private int Apr { get; }

        [JsonProperty(PropertyName = "may")]
        private int May { get; }

        [JsonProperty(PropertyName = "jun")]
        private int Jun { get; }

        [JsonProperty(PropertyName = "jul")]
        private int Jul { get; }

        [JsonProperty(PropertyName = "aug")]
        private int Aug { get; }

        [JsonProperty(PropertyName = "sep")]
        private int Sep { get; }

        [JsonProperty(PropertyName = "oct")]
        private int Oct { get; }

        [JsonProperty(PropertyName = "nov")]
        private int Nov { get; }

        [JsonProperty(PropertyName = "dec")]
        private int Dec { get; }


    }
}
