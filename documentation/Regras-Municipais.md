# Consulta de regras municipais

O comando Engineering BIM > Diagnóstico > Regras municipais lê um arquivo JSON selecionado pelo usuário e exibe os dados e avisos. O perfil é externo ao RVT. A consulta não salva o modelo nem altera suas vistas.

Use [o exemplo de perfil](../src/EngineeringBim.Revit.Host/Configuration/municipal-profile.example.json) como ponto de partida. Preencha município, UF em duas letras maiúsculas, zona, revisão e regras necessárias. Cada regra pode informar um identificador, valor, unidade, título e endereço HTTPS da fonte, dispositivo, início e fim de vigência e data da revisão. Datas usam o formato AAAA-MM-DD. Um fim de vigência vazio significa que nenhum término foi informado.

O exemplo não fornece valores normativos. A aplicação verifica a presença e a forma dos dados e compara as datas informadas com a data local do computador. A aplicação não verifica a fonte, a existência da lei, sua vigência real ou sua aplicabilidade. A conferência da legislação oficial e da situação específica do projeto é necessária para cada verificação. A lista de regras necessárias também depende do uso pretendido e deve ser definida ao implementar a verificação correspondente.

A validação no Revit 2026.5 utilizou uma cópia de obra nova e um perfil fictício incompleto. A interface exibiu seis avisos. O RVT foi fechado sem salvar e o manifesto restaurado. A consulta de uma localidade real e a execução em cópia de ampliação permanecem pendentes.