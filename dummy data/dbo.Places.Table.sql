USE [ByaHero_DummyData]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Places](
	[Place_ID] [nvarchar](10) NOT NULL,
	[Place_Name] [nvarchar](150) NOT NULL,
	[Aliases] [nvarchar](500) NULL,
	[District_ID] [nvarchar](10) NOT NULL,
	[Address] [nvarchar](255) NULL,
	[Latitude] [decimal](10, 7) NULL,
	[Longitude] [decimal](10, 7) NULL,
	[Place_Type] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[Place_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Places]  WITH CHECK ADD  CONSTRAINT [FK_Places_Districts] FOREIGN KEY([District_ID])
REFERENCES [dbo].[Districts] ([District_ID])
GO
ALTER TABLE [dbo].[Places] CHECK CONSTRAINT [FK_Places_Districts]
GO
