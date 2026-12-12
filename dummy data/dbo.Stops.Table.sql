USE [ByaHero_DummyData]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Stops](
	[Stop_ID] [nvarchar](10) NOT NULL,
	[Stop_Name] [nvarchar](150) NOT NULL,
	[Aliases] [nvarchar](500) NULL,
	[Place_ID] [nvarchar](10) NULL,
	[District_ID] [nvarchar](10) NOT NULL,
	[Latitude] [decimal](10, 7) NULL,
	[Longitude] [decimal](10, 7) NULL,
	[Stop_Type] [nvarchar](50) NULL,
	[Data_Status] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Stop_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Stops]  WITH CHECK ADD  CONSTRAINT [FK_Stops_Districts] FOREIGN KEY([District_ID])
REFERENCES [dbo].[Districts] ([District_ID])
GO
ALTER TABLE [dbo].[Stops] CHECK CONSTRAINT [FK_Stops_Districts]
GO
ALTER TABLE [dbo].[Stops]  WITH CHECK ADD  CONSTRAINT [FK_Stops_Places] FOREIGN KEY([Place_ID])
REFERENCES [dbo].[Places] ([Place_ID])
GO
ALTER TABLE [dbo].[Stops] CHECK CONSTRAINT [FK_Stops_Places]
GO
