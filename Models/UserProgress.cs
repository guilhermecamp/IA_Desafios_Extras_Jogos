namespace ML_2025.Models
{
    public class UserProgress
    {
        public int CompletedChallenges { get; set; } = 0;
        public int EasyChallenges { get; set; } = 0;
        public int MediumChallenges { get; set; } = 0;
        public int HardChallenges { get; set; } = 0;
        public List<string> CompletedList { get; set; } = new List<string>();
        
        public bool IsComplete => CompletedChallenges >= 5;
        
        public string GetTitle()
        {
            if (!IsComplete) return "Em Progresso";
            
            if (HardChallenges >= 3) return "Mestre Consolidado";
            if (MediumChallenges >= 3) return "Explorador Dedicado";
            if (EasyChallenges >= 3) return "Iniciante Interessado";
            
            if (EasyChallenges >= 2 && MediumChallenges >= 2) return "Aventureiro Equilibrado";
            if (EasyChallenges >= 2 && HardChallenges >= 2) return "Jogador Adaptativo";
            if (MediumChallenges >= 2 && HardChallenges >= 2) return "Veterano Confiável";
            
            return "Gamer Certificado";
        }
    }
}