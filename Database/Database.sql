-- DROP tables in correct order (if needed)
-- DROP TABLE Comment, ProjectMaterial, Project, [User], Role, Material, Area, Log;

-- TABLE: Area
CREATE TABLE [dbo].[Area] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(128) NOT NULL,
    CONSTRAINT [PK_Area] PRIMARY KEY ([Id])
);

-- TABLE: Material
CREATE TABLE [dbo].[Material] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(128) NOT NULL,
    CONSTRAINT [PK_Material] PRIMARY KEY ([Id])
);

-- TABLE: Role
CREATE TABLE [dbo].[Role] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_Role] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Role_Name] UNIQUE ([Name])
);
-- Insert predefined roles into Role table
INSERT INTO [dbo].[Role] ([Name])
VALUES 
    ('Admin'),  -- Will get Id = 1
    ('User');   -- Will get Id = 2


-- TABLE: User
CREATE TABLE [dbo].[User] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Username] NVARCHAR(50) NOT NULL,
    [PwdHash] NVARCHAR(256) NOT NULL,
    [PwdSalt] NVARCHAR(256) NOT NULL,
    [FirstName] NVARCHAR(256) NOT NULL,
    [LastName] NVARCHAR(256) NOT NULL,
    [Email] NVARCHAR(256) NOT NULL,
    [Phone] NVARCHAR(256) NULL,
    [RoleId] INT NOT NULL DEFAULT 2,
    CONSTRAINT [PK_User] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_User_Role] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Role]([Id])
);

-- TABLE: Project
CREATE TABLE [dbo].[Project] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Title] NVARCHAR(256) NOT NULL,
    [Description] NVARCHAR(MAX) NOT NULL,
    [ImageUrl] NVARCHAR(256) NULL,
    [AreaId] INT NOT NULL,
    [CreatedByUserId] INT NULL,
    [IsApproved] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Project] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Project_Area] FOREIGN KEY ([AreaId]) REFERENCES [dbo].[Area]([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Project_User] FOREIGN KEY ([CreatedByUserId]) REFERENCES [dbo].[User]([Id]) ON DELETE NO ACTION
);

-- TABLE: ProjectMaterial
CREATE TABLE [dbo].[ProjectMaterial] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [ProjectId] INT NOT NULL,
    [MaterialId] INT NOT NULL,
    CONSTRAINT [PK_ProjectMaterial] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProjectMaterial_Project] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Project]([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProjectMaterial_Material] FOREIGN KEY ([MaterialId]) REFERENCES [dbo].[Material]([Id]) ON DELETE NO ACTION
);

-- TABLE: Comment
CREATE TABLE [dbo].[Comment] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Content] NVARCHAR(500) NOT NULL,
    [ProjectId] INT NOT NULL,
    [UserId] INT NULL,
    [PostedAt] DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Comment] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Comment_Project] FOREIGN KEY ([ProjectId]) REFERENCES [dbo].[Project]([Id]),
    CONSTRAINT [FK_Comment_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[User]([Id])
);

-- TABLE: Log
CREATE TABLE [dbo].[Log] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Timestamp] DATETIME NOT NULL,
    [Level] INT NOT NULL,
    [Message] NVARCHAR(1024) NOT NULL,
    [Error] NVARCHAR(MAX),
    CONSTRAINT [PK_Log] PRIMARY KEY ([Id])
);
-- ============================
-- INSERTAR ÁREAS
-- ============================
INSERT INTO [dbo].[Area] ([Name]) VALUES
('Sustainability'),
('Architecture'),
('Art'),
('Recycling'),
('DIY');

-- ============================
-- INSERTAR MATERIALES
-- ============================
INSERT INTO [dbo].[Material] ([Name]) VALUES
('Plastic'),
('Wood'),
('Glass');

-- ============================
-- INSERTAR USUARIOS
-- ============================
-- Suponiendo que RoleId 1 = Admin, RoleId 2 = User
INSERT INTO [dbo].[User] ([Username], [PwdHash], [PwdSalt], [FirstName], [LastName], [Email], [Phone], [RoleId]) VALUES
('admin1', 'hash1', 'salt1', 'Alice', 'Admin', 'alice.admin@example.com', '1234567890', 1), -- ID = 1
('user1',  'hash2', 'salt2', 'Bob', 'Builder', 'bob.builder@example.com', '1234567891', 2), -- ID = 2
('user2',  'hash3', 'salt3', 'Charlie', 'Craft', 'charlie.craft@example.com', '1234567892', 2), -- ID = 3
('user3',  'hash4', 'salt4', 'Dana', 'Design', 'dana.design@example.com', '1234567893', 2), -- ID = 4
('user4',  'hash5', 'salt5', 'Eve', 'Engineer', 'eve.engineer@example.com', '1234567894', 2); -- ID = 5

-- ============================
-- INSERTAR PROYECTOS
-- ============================
INSERT INTO [dbo].[Project] ([Title], [Description], [ImageUrl], [AreaId], [CreatedByUserId], [IsApproved])
VALUES 
('Plastic Garden Planters', 'DIY planters using recycled plastic bottles.', NULL, 1, 2, 1),
('Wooden Birdhouse', 'A birdhouse made with leftover wood.', NULL, 2, 3, 1),
('Glass Mosaic Table', 'A coffee table decorated with broken glass mosaics.', NULL, 3, 2, 0),
('Recycled Plastic Art', 'Art made from bottle caps.', NULL, 3, 4, 1),
('Wood Pallet Bookshelf', 'Bookshelf made from shipping pallets.', NULL, 2, 2, 1),
('Glass Bottle Lamps', 'Lamp project using old glass bottles.', NULL, 4, 5, 1),
('Plastic Brick Wall', 'Wall made from compacted plastic bricks.', NULL, 1, 2, 0),
('Wooden Toy Car', 'Handmade toy car from wood.', NULL, 2, 3, 1),
('Glass Jar Garden', 'Indoor plants in glass jars.', NULL, 5, 4, 1),
('Plastic Bag Rug', 'Braided rug made from plastic bags.', NULL, 1, 2, 0);

-- ============================
-- INSERTAR RELACIÓN PROYECTO-MATERIAL
-- ============================
INSERT INTO [dbo].[ProjectMaterial] ([ProjectId], [MaterialId]) VALUES
(1, 1),  -- Plastic
(2, 2),  -- Wood
(3, 3),  -- Glass
(4, 1),
(5, 2),
(6, 3),
(7, 1),
(8, 2),
(9, 3),
(10, 1);

-- ============================
-- INSERTAR COMENTARIOS
-- ============================
INSERT INTO [dbo].[Comment] ([Content], [ProjectId], [UserId])
VALUES
('Great idea! I might try this with my kids.', 1, 3),
('Looks awesome, do you have a tutorial?', 2, 4),
('This is so creative!', 3, 2),
('I love how colorful this is.', 4, 5),
('Do you need any special tools?', 5, 2),
('Nice reuse of materials.', 6, 3),
('Is it weather-resistant?', 1, 4),
('What type of wood did you use?', 2, 2),
('Perfect for small spaces!', 9, 5),
('How long did it take to make?', 10, 3);