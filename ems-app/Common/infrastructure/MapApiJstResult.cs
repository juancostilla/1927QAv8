using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace ems_app.Common.infrastructure
{
    public class MapApiJstResult
    {

        public class JstSingleResult
        {
            [JsonProperty("validPdfFormat")]
            public bool ValidPdfFormat { get; set; }

            [JsonProperty("readablePDF")]
            public bool ReadablePDF { get; set; }

            [JsonProperty("multipleVeterans")]
            public bool MultipleVeterans { get; set; }

            [JsonProperty("foundOnJst")]
            public bool FoundOnJst { get; set; }

            [JsonProperty("dlptScores")]
            public bool DlptScores { get; set; }

            [JsonProperty("dsstScores")]
            public bool DsstScores { get; set; }

            [JsonProperty("veteranJstResult")]
            public VeteranJstResult VeteranJstResult { get; set; }

            [JsonProperty("errorMessage")]
            public string ErrorMessage { get; set; }
        }

        public class JstMultipleResult
        {
            [JsonProperty("validPdfFormat")]
            public bool ValidPdfFormat { get; set; }

            [JsonProperty("readablePDF")]
            public bool ReadablePDF { get; set; }

            [JsonProperty("multipleVeterans")]
            public bool MultipleVeterans { get; set; }

            [JsonProperty("dlptScores")]
            public bool DlptScores { get; set; }

            [JsonProperty("dsstScores")]
            public bool DsstScores { get; set; }

            [JsonProperty("veteranJstResult")]
            public List<VeteranJstResult> VeteranJstResult { get; set; }

            [JsonProperty("errorMessage")]
            public string ErrorMessage { get; set; }
        }

        public class VeteranJstResult
        {
            [JsonProperty("veteranId")]
            public int VeteranId { get; set; }

            [JsonProperty("firstName")]
            public string FirstName { get; set; }

            [JsonProperty("lastName")]
            public string LastName { get; set; }

            [JsonProperty("collegeNameOnJst")]
            public string CollegeNameOnJst { get; set; }

            [JsonProperty("crSetToNa")]
            public bool CrSetToNa { get; set; }

            [JsonProperty("noticeMessage")]
            public string NoticeMessage { get; set; }

            [JsonProperty("errorMessage")]
            public string ErrorMessage { get; set; }
        }



    }
}