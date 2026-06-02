-- =============================================================================
-- SpaceTech Catalog - Database Seed
-- =============================================================================
-- Seeds demonstration data for the `spacetechcatalog` database:
--   - >= 10 CategoriasImpacto (impact sectors)
--   - >= 10 Usuarios (at least one Administrador and one Pesquisador)
--   - >= 10 Tecnologias, including the 10 mandatory demonstration technologies
--
-- Run AFTER database/schema.sql.
--
-- -----------------------------------------------------------------------------
-- PASSWORD / BCrypt NOTE (Requirements 3.5, 4 / Property 1)
-- -----------------------------------------------------------------------------
-- Every Usuarios.SenhaHash below is a REAL BCrypt hash (60 chars, `$2a$`
-- prefix, work factor 11) generated with the BCrypt.Net-Next library and
-- self-verified with BCrypt.Verify. Plaintext is NEVER stored.
--
--   *** Every seed user logs in with the password:  Senha123!  ***
--
-- Each row uses a distinct genuine hash (BCrypt salts every hash), so the
-- same plaintext maps to a different 60-char string per user. You can log in
-- with any seeded email and the password above to verify authentication.
--
-- -----------------------------------------------------------------------------
-- IDEMPOTENCY NOTE (Requirements 3.11, 3.12 / Property 9)
-- -----------------------------------------------------------------------------
-- This script assumes an EMPTY set of seed tables (a freshly created database
-- via schema.sql). To make re-runs safe it clears the three tables first, in
-- FK-safe order, before inserting. The explicit Id values and FK references
-- below are therefore deterministic regardless of prior AUTO_INCREMENT state.
-- =============================================================================

USE spacetechcatalog;

-- Clear existing seed data in FK-safe order so the script can be re-run
-- without violating foreign keys or producing duplicate-email errors.
SET FOREIGN_KEY_CHECKS = 0;
DELETE FROM Tecnologias;
DELETE FROM CategoriasImpacto;
DELETE FROM Usuarios;
ALTER TABLE Tecnologias        AUTO_INCREMENT = 1;
ALTER TABLE CategoriasImpacto  AUTO_INCREMENT = 1;
ALTER TABLE Usuarios           AUTO_INCREMENT = 1;
SET FOREIGN_KEY_CHECKS = 1;

-- -----------------------------------------------------------------------------
-- CategoriasImpacto  (Requirements 3.7)
-- 12 impact sectors, each with Nome (NOT NULL), Descricao, and Icone.
-- Explicit Ids 1..12 so Tecnologias can reference them deterministically.
-- -----------------------------------------------------------------------------
INSERT INTO CategoriasImpacto (Id, Nome, Descricao, Icone) VALUES
    (1,  'Saúde',         'Tecnologias espaciais aplicadas à medicina, diagnóstico e bem-estar.',          'bi-heart-pulse'),
    (2,  'Agricultura',   'Monitoramento de lavouras, sensoriamento remoto e segurança alimentar.',        'bi-flower1'),
    (3,  'Consumo',       'Produtos do dia a dia derivados de pesquisa espacial.',                          'bi-bag'),
    (4,  'Comunicação',   'Satélites, navegação e transmissão de dados ao redor do planeta.',              'bi-broadcast'),
    (5,  'Segurança',     'Sistemas de alerta, defesa civil e proteção de pessoas e bens.',                'bi-shield-check'),
    (6,  'Energia',       'Geração, armazenamento e eficiência energética inspiradas no espaço.',          'bi-lightning-charge'),
    (7,  'Transporte',    'Mobilidade, logística e navegação por satélite.',                               'bi-truck'),
    (8,  'Meio Ambiente', 'Observação da Terra, clima e gestão de recursos naturais.',                     'bi-globe-americas'),
    (9,  'Educação',      'Ferramentas e conteúdos educacionais derivados da exploração espacial.',        'bi-mortarboard'),
    (10, 'Indústria',     'Materiais avançados, manufatura e ferramentas industriais.',                    'bi-gear-wide-connected'),
    (11, 'Construção',    'Materiais estruturais, isolamento térmico e engenharia civil.',                 'bi-buildings'),
    (12, 'Exploração',    'Robótica, instrumentação e tecnologias de exploração planetária.',              'bi-rocket-takeoff');

-- -----------------------------------------------------------------------------
-- Usuarios  (Requirements 3.5, 3.6)
-- 12 users with UNIQUE emails. Perfil is "Administrador" or "Pesquisador".
-- Each SenhaHash is a REAL 60-char BCrypt hash of "Senha123!" (work factor 11).
-- Explicit Ids 1..12 so Tecnologias.CriadoPorUsuarioId can reference them.
-- -----------------------------------------------------------------------------
INSERT INTO Usuarios (Id, Nome, Email, SenhaHash, Perfil) VALUES
    (1,  'Ana Lima',          'ana.lima@spacetech.com',       '$2a$11$mZleoIsNUdHjF1okNg7IoO6HVZgEIhQHllDdYn2laeiKl3JIX/hM.', 'Administrador'),
    (2,  'Bruno Carvalho',    'bruno.carvalho@spacetech.com', '$2a$11$/W2XYzs5Lu6myX6n6ZVpc.NwJ1LidvL3m4xBTi8CqAgvvMaCdj4Hy', 'Administrador'),
    (3,  'Carla Mendes',      'carla.mendes@spacetech.com',   '$2a$11$Bw2F3J2aeb6WaapbFwpRZOlvuUtb4.KntiwAMRG9y55qQ6hOvg8oG', 'Pesquisador'),
    (4,  'Diego Santos',      'diego.santos@spacetech.com',   '$2a$11$pwHJG..UwqAxS2ePa6yJueU.EVz3lVplfBbDDsG.e/9gZSI5Y8GIO', 'Pesquisador'),
    (5,  'Elaine Rocha',      'elaine.rocha@spacetech.com',   '$2a$11$yUS1F5R9IyAYGk3pWtlhwunG/PSPrXdXGv8YDDO4g5pmRxTc.HJ32', 'Pesquisador'),
    (6,  'Felipe Araujo',     'felipe.araujo@spacetech.com',  '$2a$11$8RbDCBg8xOMYCmCJ0XFr9eRBKp93qX6W26d7O/QoRDhUtuwMegRE.', 'Pesquisador'),
    (7,  'Gabriela Souza',    'gabriela.souza@spacetech.com', '$2a$11$FzySLzmmppovl0LN0iD9DurLK9pEt79eIcSM812GnhPbNRAYDNOOW', 'Pesquisador'),
    (8,  'Henrique Dias',     'henrique.dias@spacetech.com',  '$2a$11$8K/5p368Lu6t/4r0kImYn.eZxK8t00OLYUYVUB1isxj4A/RfdP.uS', 'Pesquisador'),
    (9,  'Isabela Nunes',     'isabela.nunes@spacetech.com',  '$2a$11$SzbOnlC08uyUlLfdUsqi7OodcWXv/z1/iV/m39cjFiYTvV5Yg9L26', 'Pesquisador'),
    (10, 'João Pereira',      'joao.pereira@spacetech.com',   '$2a$11$CsxZm9oUOJ5hM.9l2/PhEe1DJH7MUECYp7mOj9b6rQZQ74ZP8gj3u', 'Pesquisador'),
    (11, 'Karina Oliveira',   'karina.oliveira@spacetech.com','$2a$11$Lqvx5iDKGjcpKRxVf7XT8uvc1zpwzxYIEM83khmaBiOQVNBgAUwg6', 'Administrador'),
    (12, 'Lucas Fernandes',   'lucas.fernandes@spacetech.com','$2a$11$jAh8/nDS8a2yZwUvw9gygeGdFaUjRVbHRWS3lW6uql8tnnn4OdReC', 'Pesquisador');

-- -----------------------------------------------------------------------------
-- Tecnologias  (Requirements 3.8, 3.9, 3.10 / Property 6)
-- 12 technologies. The first 10 are the MANDATORY demonstration technologies,
-- each with a non-empty MissaoEspacialRelacionada, a valid CategoriaImpactoId
-- (1..12) and a valid CriadoPorUsuarioId (1..12). Descricao is NOT NULL.
-- -----------------------------------------------------------------------------
INSERT INTO Tecnologias
    (Id, Nome, Descricao, AnoOrigem, MissaoEspacialRelacionada, ImagemUrl, CategoriaImpactoId, CriadoPorUsuarioId) VALUES
    (1,  'Memory Foam',
         'Espuma viscoelástica desenvolvida para amortecer impactos e melhorar o conforto e a segurança dos assentos das aeronaves espaciais. Hoje é usada em colchões, travesseiros, calçados e equipamentos médicos.',
         1966, 'NASA Ames Research Center - Programa Apollo', 'https://images.example.com/memory-foam.jpg', 1, 1),
    (2,  'Smartphone Cameras',
         'Sensores de imagem CMOS compactos e de baixo consumo criados para câmeras de naves e sondas. Tornaram-se a base das câmeras presentes em praticamente todos os smartphones modernos.',
         1990, 'NASA Jet Propulsion Laboratory', 'https://images.example.com/cmos-camera.jpg', 3, 3),
    (3,  'GPS/Satellite Navigation',
         'Sistema de posicionamento global baseado em constelação de satélites que fornece localização e tempo precisos em qualquer ponto da Terra, sustentando navegação, logística e mapeamento.',
         1978, 'Programa NAVSTAR GPS - Departamento de Defesa dos EUA', 'https://images.example.com/gps.jpg', 4, 2),
    (4,  'Water Filters',
         'Tecnologia de filtragem e purificação de água desenvolvida para reciclar e tornar potável a água a bordo de espaçonaves. Aplicada em filtros domésticos e em comunidades sem acesso a água tratada.',
         1970, 'Programa Apollo - Sistemas de Suporte à Vida', 'https://images.example.com/water-filter.jpg', 1, 4),
    (5,  'Cordless Tools',
         'Ferramentas elétricas portáteis e sem fio criadas para que astronautas coletassem amostras na superfície lunar. Deram origem às furadeiras e aspiradores sem fio de uso doméstico.',
         1968, 'Programa Apollo - Coleta de amostras lunares', 'https://images.example.com/cordless-tools.jpg', 10, 5),
    (6,  'CT Scan',
         'A tomografia computadorizada evoluiu a partir de técnicas de processamento digital de imagens desenvolvidas para realçar fotografias da Lua, permitindo diagnósticos médicos não invasivos.',
         1971, 'NASA Jet Propulsion Laboratory - Processamento de imagens lunares', 'https://images.example.com/ct-scan.jpg', 1, 1),
    (7,  'Thermal Insulation',
         'Materiais de isolamento térmico multicamadas (mantas reflexivas) desenvolvidos para proteger naves e astronautas de temperaturas extremas. Usados em edifícios, roupas térmicas e cobertores de emergência.',
         1964, 'Programa Apollo - Proteção térmica de naves', 'https://images.example.com/thermal-insulation.jpg', 11, 6),
    (8,  'Cochlear Implant',
         'Implante auditivo que converte som em sinais elétricos enviados ao nervo auditivo, derivado de pesquisas em eletrônica e sensores conduzidas por engenheiros da NASA.',
         1977, 'NASA - Pesquisa em sensores e eletrônica', 'https://images.example.com/cochlear-implant.jpg', 1, 7),
    (9,  'Hurricane Warning System',
         'Sistemas de alerta de furacões baseados em satélites meteorológicos que observam a formação e a trajetória de tempestades, permitindo evacuações e salvando vidas.',
         1960, 'Programa de Satélites Meteorológicos TIROS', 'https://images.example.com/hurricane-warning.jpg', 5, 2),
    (10, 'Vacuum Food Preservation',
         'Técnicas de liofilização e embalagem a vácuo desenvolvidas para conservar alimentos das missões espaciais sem refrigeração, hoje comuns em alimentos de prateleira e de camping.',
         1969, 'Programa Apollo - Alimentação dos astronautas', 'https://images.example.com/freeze-dried-food.jpg', 3, 8),
    (11, 'Scratch-Resistant Lenses',
         'Revestimento resistente a riscos para lentes e visores, originado de pesquisas para proteger capacetes e equipamentos espaciais. Usado em óculos e lentes de uso diário.',
         1983, 'NASA Ames Research Center - Revestimentos de visores', 'https://images.example.com/scratch-resistant-lenses.jpg', 3, 9),
    (12, 'Solar Panels',
         'Células fotovoltaicas de alta eficiência aprimoradas para gerar energia em satélites e sondas no espaço, hoje amplamente usadas para geração de energia limpa na Terra.',
         1958, 'Satélite Vanguard 1 - Primeira aplicação fotovoltaica em órbita', 'https://images.example.com/solar-panels.jpg', 6, 11);
