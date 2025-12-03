using System;

namespace ML_2025.Models
{
    public class InputLogEntry
    {
        public string? SituacaoDigitada { get; set; }
        public DateTime DataRegistro { get; set; }
        public ChallengeResponse? DesafiosGerados { get; set; }
    }
}
