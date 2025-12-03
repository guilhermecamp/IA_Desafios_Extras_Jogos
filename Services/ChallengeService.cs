using ML_2025.Models;

namespace ML_2025.Services
{
    public static class ChallengeService
    {
        private static readonly Dictionary<string, List<string>> GameChallenges = new()
        {
            ["Counter-Strike"] = new List<string>
            {
                "Vença 3 rounds em uma partida", "Consiga 5 eliminações em uma partida", "Compre e use colete em 3 rounds", "Plante ou desarme a bomba uma vez", "Jogue uma partida completa sem sair",
                "Consiga 15 eliminações em uma partida", "Vença 5 rounds seguidos", "Faça 3 headshots em um round", "Vença uma situação 1v2", "Compre equipamentos para o time 3 vezes",
                "Faça um ace (5 eliminações em um round)", "Vença uma partida 16-0", "Consiga 30 eliminações em uma partida", "Vença uma situação 1v4", "Faça 10 headshots em uma partida"
            },
            ["GTA V"] = new List<string>
            {
                "Complete uma missão de taxi", "Compre roupas novas para seu personagem", "Tire uma foto em um ponto turístico", "Dirija sem bater por 5 minutos", "Assalte uma loja de conveniência",
                "Complete 3 assaltos seguidos", "Escape de 4 estrelas de procurado", "Complete um salto acrobático perfeitamente", "Vença uma corrida de rua", "Sobreviva 10 minutos com máximo de estrelas",
                "Complete todos os assaltos com a mesma equipe", "Consiga 50 eliminações em uma sessão", "Complete o desafio Criminal Mastermind", "Chegue ao nível 100 no Online", "Possua 10 supercarros diferentes"
            },
            ["FIFA"] = new List<string>
            {
                "Marque 3 gols em uma partida", "Vença uma partida contra a IA", "Complete 10 passes seguidos", "Faça um desarme bem-sucedido", "Marque um gol de cabeça",
                "Vença 5 partidas seguidas", "Marque de fora da área", "Mantenha o gol a zero por 3 partidas", "Vença uma disputa de pênaltis", "Complete um desafio do Ultimate Team",
                "Faça um hat-trick no Modo Carreira", "Vença um torneio sem perder", "Chegue à Divisão 1 no Online", "Marque 100 gols no Modo Carreira", "Vença a Champions League no Modo Técnico"
            },
            ["Minecraft"] = new List<string>
            {
                "Construa uma casa com porta e janelas", "Mine 10 blocos de pedra", "Faça uma espada de madeira", "Encontre e colete 5 tipos de comida", "Durma em uma cama à noite",
                "Encontre diamantes no modo sobrevivência", "Construa uma fazenda com 3 cultivos diferentes", "Crie um mecanismo de redstone", "Domestique um lobo ou gato", "Construa uma ponte sobre lava",
                "Derrote o Ender Dragon", "Construa um castelo com 4 torres", "Crie uma fazenda automática", "Chegue ao Nether e volte em segurança", "Colete todas as conquistas em um mundo"
            },
            ["League of Legends"] = new List<string>
            {
                "Consiga 3 eliminações em uma partida", "Compre todos os itens recomendados", "Use sua ultimate 5 vezes", "Coloque 10 wards durante uma partida", "Ajude o time a conseguir a primeira torre",
                "Consiga um pentakill", "Vença sua lane contra o oponente", "Consiga 200+ CS em 20 minutos", "Tenha 10+ assistências em um jogo", "Vença uma partida ranqueada",
                "Chegue ao rank Ouro ou superior", "Faça um quadrakill com a ultimate", "Vença uma partida perdendo por 10k de ouro", "Domine 3 campeões diferentes", "Vença 10 partidas ranqueadas seguidas"
            },
            ["Valorant"] = new List<string>
            {
                "Vença 5 rounds em uma partida", "Consiga 10 eliminações em uma partida", "Use sua ultimate uma vez", "Compre colete e arma completos", "Plante o spike 3 vezes",
                "Consiga 20 eliminações em uma partida", "Vença um round 1v2", "Vença uma partida 13-3 ou melhor", "Faça 5 headshots em uma partida", "Seja o melhor do seu time",
                "Faça um ace (5 eliminações em um round)", "Vença um round 1v4", "Consiga 30+ eliminações em uma partida", "Chegue ao rank Imortal", "Vença 15 partidas competitivas seguidas"
            },
            ["Free Fire"] = new List<string>
            {
                "Sobreviva até o top 20", "Consiga 3 eliminações em uma partida", "Colete um pacote de suprimentos", "Reviva um companheiro de equipe", "Dirija um veículo por 2 minutos",
                "Vença uma partida solo", "Consiga 8+ eliminações em uma partida", "Sobreviva até o círculo final", "Vença uma partida em squad com amigos", "Faça um headshot de 100m+",
                "Vença 5 partidas seguidas", "Consiga 15+ eliminações em uma partida", "Vença uma partida só com armas brancas", "Chegue ao rank Grão-Mestre", "Elimine um squad inteiro sozinho"
            },
            ["Call of Duty"] = new List<string>
            {
                "Elimine 10 inimigos em uma partida", "Vença 3 partidas no multiplayer", "Complete 2 objetivos em domínio", "Faça 5 headshots", "Use 3 armas diferentes",
                "Faça uma killstreak de 15", "Vença 5 partidas seguidos", "Complete modo campanha", "Chegue ao prestigio 1", "Domine um mapa específico",
                "Faça nuclear (30 kills sem morrer)", "Ganhe 20 partidas seguidas", "Complete todos os desafios de camuflagem", "Chegue ao topo do ranking", "Vença um torneio competitivo"
            },
            ["Clash of Clans"] = new List<string>
            {
                "Ataque 5 bases inimigas", "Colete 100k de ouro", "Atualize 3 construções", "Participe de uma guerra de clã", "Doe tropas para colegas",
                "Chegue ao CV nível 7", "Vença 10 ataques seguidos", "Complete todas as estrelas de uma guerra", "Acumule 1 milhão de cada recurso", "Crie uma defesa perfeita",
                "Chegue ao CV máximo", "Vença 100 guerras de clã", "Complete todas as conquistas", "Lidere um clã de 50 membros", "Chegue ao topo da liga"
            },
            ["Jogos de Luta"] = new List<string>
            {
                "Vença 3 partidas seguidas", "Aprenda 5 movimentos de combo", "Complete o modo tutorial", "Jogue com 3 personagens diferentes", "Vença usando apenas golpes especiais",
                "Consiga 10 vitórias consecutivas", "Domine a lista de movimentos de um personagem", "Vença um torneio", "Derrote o modo arcade no difícil", "Execute 20 combos perfeitos",
                "Chegue ao maior rank online", "Vença um torneio principal", "Domine 5 personagens diferentes", "Consiga 50 vitórias consecutivas", "Complete todas as histórias dos personagens"
            }
        };

        public static ChallengeResponse? GetChallengesForGame(string? gameName)
        {
            if (string.IsNullOrWhiteSpace(gameName) || !GameChallenges.TryGetValue(gameName, out var challenges))
                return null;

            var random = new Random();
            return new ChallengeResponse
            {
                EasyChallenge = challenges[random.Next(0, 5)],
                MediumChallenge = challenges[random.Next(5, 10)],
                HardChallenge = challenges[random.Next(10, 15)],
                DetectedGame = gameName
            };
        }

        public static ChallengeResponse? GetChallengesForGameAndLog(string? gameName, string? inputSituation, Microsoft.AspNetCore.Hosting.IWebHostEnvironment? env)
        {
            var response = GetChallengesForGame(gameName);
            try
            {
                if (env != null && response != null)
                {
                    var entry = new ML_2025.Models.InputLogEntry
                    {
                        SituacaoDigitada = inputSituation,
                        DataRegistro = System.DateTime.Now,
                        DesafiosGerados = response
                    };

                    FeedbackLogger.AppendAllRequest(env, entry);
                }
            }
            catch
            {
            }

            return response;
        }

        public static string? DetectGameFromSituation(string? situation)
        {
            if (string.IsNullOrWhiteSpace(situation))
                return null;

            if (GameModelBuilder.IsModelReady)
            {
                try
                {
                    var mlPrediction = GameModelBuilder.PredictGame(situation);
                    
                    if (mlPrediction != null && mlPrediction.Confidence > 0.75f)
                    {
                        return mlPrediction.PredictedGame ?? DetectGameFromKeywords(situation);
                    }
                }
                catch
                {
                }
            }
            
            return DetectGameFromKeywords(situation);
        }

        private static string? DetectGameFromKeywords(string? situation)
        {
            if (string.IsNullOrWhiteSpace(situation))
                return null;

            var lowerSituation = situation.ToLower().Trim();

            // Counter-Strike
            if (lowerSituation.Contains("cs") || lowerSituation.Contains("counter strike") || lowerSituation.Contains("counter-strike") ||
                lowerSituation.Contains("bomba") || lowerSituation.Contains("plantar") || lowerSituation.Contains("defusar") ||
                lowerSituation.Contains("awp") || lowerSituation.Contains("ak47") || lowerSituation.Contains("m4a1") || lowerSituation.Contains("desert eagle") || lowerSituation.Contains("deagle") ||
                lowerSituation.Contains("granada flash") || lowerSituation.Contains("flash") || lowerSituation.Contains("granada de fumaça") || lowerSituation.Contains("smoke") ||
                lowerSituation.Contains("he") || lowerSituation.Contains("molotov") || lowerSituation.Contains("incendiária") ||
                lowerSituation.Contains("eco") || lowerSituation.Contains("forçado") || lowerSituation.Contains("força") ||
                lowerSituation.Contains("clutch") || lowerSituation.Contains("ace") || lowerSituation.Contains("kill") || lowerSituation.Contains("frag") ||
                lowerSituation.Contains("bala na cabeça") || lowerSituation.Contains("headshot") || lowerSituation.Contains("spray") ||
                lowerSituation.Contains("varado") || lowerSituation.Contains("wallbang") || lowerSituation.Contains("prefire") ||
                lowerSituation.Contains("mira") || lowerSituation.Contains("rush") || lowerSituation.Contains("time terrorista") || lowerSituation.Contains("time contra terrorista") ||
                lowerSituation.Contains("site a") || lowerSituation.Contains("site b") || lowerSituation.Contains("meio") || lowerSituation.Contains("liga") || lowerSituation.Contains("fundo") ||
                lowerSituation.Contains("apartamentos") || lowerSituation.Contains("palace") || lowerSituation.Contains("dust2") || lowerSituation.Contains("mirage") ||
                lowerSituation.Contains("inferno") || lowerSituation.Contains("overpass") || lowerSituation.Contains("train") || lowerSituation.Contains("nuke") || lowerSituation.Contains("vertigo"))
                return "Counter-Strike";

            // GTA V
            if (lowerSituation.Contains("gta") || lowerSituation.Contains("grand theft auto") || lowerSituation.Contains("los santos") ||
                lowerSituation.Contains("assalto") || lowerSituation.Contains("heist") || lowerSituation.Contains("trevor") || lowerSituation.Contains("michael") || lowerSituation.Contains("franklin") ||
                lowerSituation.Contains("grove street") || lowerSituation.Contains("vinewood") || lowerSituation.Contains("online") || lowerSituation.Contains("rp") || lowerSituation.Contains("roleplay") ||
                lowerSituation.Contains("fivem") || lowerSituation.Contains("carro") || lowerSituation.Contains("roubar") || lowerSituation.Contains("polícia") ||
                lowerSituation.Contains("fuga") || lowerSituation.Contains("perseguição") || lowerSituation.Contains("procurado") || lowerSituation.Contains("estrelas") ||
                lowerSituation.Contains("casino") || lowerSituation.Contains("cayo perico") || lowerSituation.Contains("apartamento") || lowerSituation.Contains("garagem") ||
                lowerSituation.Contains("supercarro") || lowerSituation.Contains("tunar") || lowerSituation.Contains("drift") || lowerSituation.Contains("corrida") ||
                lowerSituation.Contains("loja de armas") || lowerSituation.Contains("ceo") || lowerSituation.Contains("mc") || lowerSituation.Contains("clube de moto") ||
                lowerSituation.Contains("bunker") || lowerSituation.Contains("boate") || lowerSituation.Contains("booyah") || lowerSituation.Contains("submarino") ||
                lowerSituation.Contains("oppressor") || lowerSituation.Contains("deluxo") || lowerSituation.Contains("zentorno"))
                return "GTA V";

            // FIFA
            if (lowerSituation.Contains("fifa") || lowerSituation.Contains("futebol") || lowerSituation.Contains("partida") ||
                lowerSituation.Contains("gol") || lowerSituation.Contains("golaço") || lowerSituation.Contains("pênalti") ||
                lowerSituation.Contains("ultimate team") || lowerSituation.Contains("fut") || lowerSituation.Contains("pacote") || lowerSituation.Contains("pack") ||
                lowerSituation.Contains("carta") || lowerSituation.Contains("moedas") || lowerSituation.Contains("coins") ||
                lowerSituation.Contains("sbc") || lowerSituation.Contains("desafio montagem elenco") || lowerSituation.Contains("icon") ||
                lowerSituation.Contains("ronaldinho") || lowerSituation.Contains("pelé") || lowerSituation.Contains("maradona") || lowerSituation.Contains("messi") ||
                lowerSituation.Contains("cr7") || lowerSituation.Contains("neymar") || lowerSituation.Contains("mbappe") || lowerSituation.Contains("haaland") ||
                lowerSituation.Contains("modo carreira") || lowerSituation.Contains("champions league") || lowerSituation.Contains("libertadores") ||
                lowerSituation.Contains("copa do mundo") || lowerSituation.Contains("premier league") || lowerSituation.Contains("la liga") ||
                lowerSituation.Contains("serie a") || lowerSituation.Contains("bundesliga") || lowerSituation.Contains("division rivals") ||
                lowerSituation.Contains("weekend league") || lowerSituation.Contains("fut champs") || lowerSituation.Contains("drible") ||
                lowerSituation.Contains("elástico") || lowerSituation.Contains("bicicleta"))
                return "FIFA";

            // Minecraft
            if (lowerSituation.Contains("minecraft") || lowerSituation.Contains("bloco") || lowerSituation.Contains("craftar") ||
                lowerSituation.Contains("sobrevivência") || lowerSituation.Contains("criativo") || lowerSituation.Contains("diamante") ||
                lowerSituation.Contains("nether") || lowerSituation.Contains("ender") || lowerSituation.Contains("dragão") ||
                lowerSituation.Contains("creeper") || lowerSituation.Contains("zumbi") || lowerSituation.Contains("skeleton") || lowerSituation.Contains("aranha") ||
                lowerSituation.Contains("vila") || lowerSituation.Contains("aldeão") || lowerSituation.Contains("trade") || lowerSituation.Contains("golem") ||
                lowerSituation.Contains("redstone") || lowerSituation.Contains("farm") || lowerSituation.Contains("espada encantada") ||
                lowerSituation.Contains("armadura encantada") || lowerSituation.Contains("poção") || lowerSituation.Contains("minerar") ||
                lowerSituation.Contains("portal") || lowerSituation.Contains("casa") || lowerSituation.Contains("castelo") || lowerSituation.Contains("mobs"))
                return "Minecraft";

            // League of Legends
            if (lowerSituation.Contains("lol") || lowerSituation.Contains("league of legends") || lowerSituation.Contains("mid") || lowerSituation.Contains("top") ||
                lowerSituation.Contains("jungle") || lowerSituation.Contains("adc") || lowerSituation.Contains("suporte") ||
                lowerSituation.Contains("gank") || lowerSituation.Contains("smite") || lowerSituation.Contains("ult") || lowerSituation.Contains("ulti") ||
                lowerSituation.Contains("dragão") || lowerSituation.Contains("barão") || lowerSituation.Contains("arauto") ||
                lowerSituation.Contains("pentakill") || lowerSituation.Contains("ace") || lowerSituation.Contains("torre") ||
                lowerSituation.Contains("inibidor") || lowerSituation.Contains("base") || lowerSituation.Contains("tp") ||
                lowerSituation.Contains("yasuo") || lowerSituation.Contains("lux") || lowerSituation.Contains("lee sin") ||
                lowerSituation.Contains("zed") || lowerSituation.Contains("katarina") || lowerSituation.Contains("team fight") ||
                lowerSituation.Contains("elo") || lowerSituation.Contains("ranqueada"))
                return "League of Legends";

            // Valorant
            if (lowerSituation.Contains("valorant") || lowerSituation.Contains("val") || lowerSituation.Contains("spike") ||
                lowerSituation.Contains("plantar") || lowerSituation.Contains("defusar") || lowerSituation.Contains("agente") ||
                lowerSituation.Contains("sage") || lowerSituation.Contains("jett") || lowerSituation.Contains("phoenix") ||
                lowerSituation.Contains("raze") || lowerSituation.Contains("sova") || lowerSituation.Contains("omen") ||
                lowerSituation.Contains("cypher") || lowerSituation.Contains("breach") || lowerSituation.Contains("reyna") ||
                lowerSituation.Contains("smoke") || lowerSituation.Contains("flash") || lowerSituation.Contains("heal") ||
                lowerSituation.Contains("ulti") || lowerSituation.Contains("ranked") || lowerSituation.Contains("spike rush"))
                return "Valorant";

            // Free Fire
            if (lowerSituation.Contains("free fire") || lowerSituation.Contains("ff") || lowerSituation.Contains("booyah") ||
                lowerSituation.Contains("safe") || lowerSituation.Contains("zona") || lowerSituation.Contains("gelo") ||
                lowerSituation.Contains("rush") || lowerSituation.Contains("squad") || lowerSituation.Contains("kill") ||
                lowerSituation.Contains("headshot") || lowerSituation.Contains("bala na cabeça") || lowerSituation.Contains("awm") ||
                lowerSituation.Contains("sniper") || lowerSituation.Contains("alok") || lowerSituation.Contains("cr7") ||
                lowerSituation.Contains("airdrop") || lowerSituation.Contains("kit médico") || lowerSituation.Contains("reviver") ||
                lowerSituation.Contains("ranqueada") || lowerSituation.Contains("diamante") || lowerSituation.Contains("ouro") ||
                lowerSituation.Contains("granada") || lowerSituation.Contains("rushadão"))
                return "Free Fire";

            // Call of Duty
            if (lowerSituation.Contains("call of duty") || lowerSituation.Contains("cod") || lowerSituation.Contains("nuke") ||
                lowerSituation.Contains("zumbi") || lowerSituation.Contains("warzone") || lowerSituation.Contains("verdansk") ||
                lowerSituation.Contains("gulag") || lowerSituation.Contains("killstreak") || lowerSituation.Contains("airstrike") ||
                lowerSituation.Contains("care package") || lowerSituation.Contains("helicóptero") || lowerSituation.Contains("sniper") ||
                lowerSituation.Contains("quickscope") || lowerSituation.Contains("lmg") || lowerSituation.Contains("ak47") ||
                lowerSituation.Contains("prestige") || lowerSituation.Contains("hardpoint") || lowerSituation.Contains("search and destroy") ||
                lowerSituation.Contains("final kill") || lowerSituation.Contains("multiplayer"))
                return "Call of Duty";

            // Clash of Clans
            if (lowerSituation.Contains("clash of clans") || lowerSituation.Contains("coc") || lowerSituation.Contains("clash") ||
                lowerSituation.Contains("aldeia") || lowerSituation.Contains("vila") || lowerSituation.Contains("quartel") ||
                lowerSituation.Contains("prefeitura") || lowerSituation.Contains("town hall") || lowerSituation.Contains("guerra de clãs") ||
                lowerSituation.Contains("ataque") || lowerSituation.Contains("defesa") || lowerSituation.Contains("estratégia") ||
                lowerSituation.Contains("tropas") || lowerSituation.Contains("barbarian king") || lowerSituation.Contains("archer queen") ||
                lowerSituation.Contains("golem") || lowerSituation.Contains("dragão") || lowerSituation.Contains("clã") ||
                lowerSituation.Contains("doar tropas") || lowerSituation.Contains("liga lendária") || lowerSituation.Contains("ouro") ||
                lowerSituation.Contains("elixir") || lowerSituation.Contains("elixir negro"))
                return "Clash of Clans";

            // Jogos de Luta
            if (lowerSituation.Contains("mortal kombat") || lowerSituation.Contains("street fighter") || lowerSituation.Contains("tekken") ||
                lowerSituation.Contains("killer instinct") || lowerSituation.Contains("the king of fighters") || lowerSituation.Contains("kof") ||
                lowerSituation.Contains("fatality") || lowerSituation.Contains("combo infinito") || lowerSituation.Contains("hadouken") ||
                lowerSituation.Contains("shoryuken") || lowerSituation.Contains("dragon punch") || lowerSituation.Contains("parry") ||
                lowerSituation.Contains("frame") || lowerSituation.Contains("ultra combo") || lowerSituation.Contains("grab") ||
                lowerSituation.Contains("agarre") || lowerSituation.Contains("super") || lowerSituation.Contains("especial") ||
                lowerSituation.Contains("mix up") || lowerSituation.Contains("pressão no canto") || lowerSituation.Contains("overhead") ||
                lowerSituation.Contains("defesa baixa"))
                return "Jogos de Luta";

            return null;
        }
    }
}