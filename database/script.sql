IF DB_ID(N'Chapter') IS NULL
BEGIN
    CREATE DATABASE [Chapter];
END
GO

USE [Chapter]
GO

USE [Chapter]
GO
/****** Objeto:  Table [dbo].[Livros]    Data do Script: 12/4/2026 2:15:15 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Livros](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Titulo] [varchar](150) NOT NULL,
	[QuantidadePaginas] [int] NULL,
	[Disponivel] [bit] NULL,
 CONSTRAINT [PK_Livros] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Usuarios]    Data do Script: 12/4/2026 2:15:16 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Email] [varchar](255) NOT NULL,
	[Senha] [varchar](120) NOT NULL,
 CONSTRAINT [PK_Usuarios] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Livros] ON 

INSERT [dbo].[Livros] ([Id], [Titulo], [QuantidadePaginas], [Disponivel]) VALUES (2, N'Titulo B', 220, 0)
INSERT [dbo].[Livros] ([Id], [Titulo], [QuantidadePaginas], [Disponivel]) VALUES (3, N'Titulo C', 300, 0)
INSERT [dbo].[Livros] ([Id], [Titulo], [QuantidadePaginas], [Disponivel]) VALUES (4, N'Titulo C', 300, 0)
INSERT [dbo].[Livros] ([Id], [Titulo], [QuantidadePaginas], [Disponivel]) VALUES (5, N'Titulo C', 300, 0)
INSERT [dbo].[Livros] ([Id], [Titulo], [QuantidadePaginas], [Disponivel]) VALUES (6, N'Titulo C', 300, 0)
INSERT [dbo].[Livros] ([Id], [Titulo], [QuantidadePaginas], [Disponivel]) VALUES (7, N'Titulo C', 300, 0)
INSERT [dbo].[Livros] ([Id], [Titulo], [QuantidadePaginas], [Disponivel]) VALUES (8, N'Livro Alterado pelo PATCH', 150, 1)
SET IDENTITY_INSERT [dbo].[Livros] OFF
GO

SET ANSI_PADDING ON
GO
/****** Objeto:  Index [UQ_Usuarios_Email]    Data do Script: 12/4/2026 2:15:16 PM ******/
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [UQ_Usuarios_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
