using iTextSharp.text;
using iTextSharp.text.pdf;
using ML_2025.Models;

namespace ML_2025.Services
{
    public static class PdfCertificateGenerator
    {
        public static byte[] GenerateCertificate(UserProgress progress)
        {
            using var memoryStream = new MemoryStream();
            var document = new Document(PageSize.A4.Rotate(), 40, 40, 40, 40); 
            var writer = PdfWriter.GetInstance(document, memoryStream);
            
            document.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 28, new BaseColor(64, 64, 64));
            var subtitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(64, 64, 64));
            var bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 14, new BaseColor(32, 32, 32));
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 15, new BaseColor(64, 64, 64));
            var userTitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 22, new BaseColor(32, 32, 32));
            var statsFont = FontFactory.GetFont(FontFactory.HELVETICA, 13, new BaseColor(64, 64, 64));
            var challengeFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(96, 96, 96));
            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, new BaseColor(96, 96, 96));
            var signatureFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 10, new BaseColor(128, 128, 128));

            // Título
            var title = new Paragraph("CERTIFICADO GAMER", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 12
            };
            document.Add(title);

            // Subtítulo
            var subtitle = new Paragraph("Game Challenge AI", subtitleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 22
            };
            document.Add(subtitle);

            // Texto do corpo
            var bodyText = new Paragraph("Certificamos que o jogador completou com sucesso 5 desafios únicos " +
                "e conquistou o prestigioso título de:", bodyFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 35
            };
            document.Add(bodyText);

            // Título do usuário
            var userTitle = new Paragraph($"\"{progress.GetTitle()}\"", userTitleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 40
            };
            document.Add(userTitle);

            // Estatísticas
            var statsTitle = new Paragraph("ESTATÍSTICAS DOS DESAFIOS", boldFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(statsTitle);

            // Status
            var stats = new Paragraph($"Fáceis: {progress.EasyChallenges} | Médios: {progress.MediumChallenges} | Difíceis: {progress.HardChallenges} | Total: {progress.CompletedChallenges}/5", statsFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 25
            };
            document.Add(stats);

            // Lista
            var challengesTitle = new Paragraph("DESAFIOS COMPLETADOS", boldFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(challengesTitle);

            // Pra criar lista de desafios removendo os indicadores de dificuldade
            foreach (var challenge in progress.CompletedList)
            {
                var cleanChallenge = challenge;
                if (challenge.Contains(":"))
                {
                    cleanChallenge = challenge.Substring(challenge.IndexOf(":") + 1).Trim();
                }
                
                var challengeItem = new Paragraph($"• {cleanChallenge}", challengeFont)
                {
                    Alignment = Element.ALIGN_LEFT,
                    IndentationLeft = 80,
                    SpacingAfter = 3
                };
                document.Add(challengeItem);
            }

            // Data e assinatura
            var footerText = new Paragraph($"Emitido em: {DateTime.Now:dd/MM/yyyy HH:mm} | Game Challenge AI - Sistema Inteligente de Desafios", signatureFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingBefore = 25
            };
            document.Add(footerText);


            var canvas = writer.DirectContentUnder;
            canvas.SaveState();
            
            // Fundo
            canvas.SetColorFill(new BaseColor(250, 248, 240));
            canvas.Rectangle(0, 0, PageSize.A4.Rotate().Width, PageSize.A4.Rotate().Height);
            canvas.Fill();
            
            // Borda externa
            canvas.SetColorStroke(new BaseColor(139, 69, 19));
            canvas.SetLineWidth(4);
            canvas.Rectangle(20, 20, PageSize.A4.Rotate().Width - 40, PageSize.A4.Rotate().Height - 40);
            canvas.Stroke();
            
            // Borda interna
            canvas.SetColorStroke(new BaseColor(218, 165, 32));
            canvas.SetLineWidth(2);
            canvas.Rectangle(28, 28, PageSize.A4.Rotate().Width - 56, PageSize.A4.Rotate().Height - 56);
            canvas.Stroke();
            
            canvas.RestoreState();

            document.Close();
            return memoryStream.ToArray();
        }
    }
}