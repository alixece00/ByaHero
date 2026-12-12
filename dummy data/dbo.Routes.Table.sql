USE [ByaHero_DummyData]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Routes](
	[Route_ID] [nvarchar](10) NOT NULL,
	[Route_Name] [nvarchar](200) NOT NULL,
	[Transport_Type] [nvarchar](50) NOT NULL,
	[Origin_District] [nvarchar](10) NULL,
	[Destination_District] [nvarchar](10) NULL,
	[Avg_Speed_Kph] [decimal](6, 2) NULL,
	[Base_Fare] [decimal](10, 2) NULL,
	[Per_Km_Fare] [decimal](10, 2) NULL,
	[Free_Km] [decimal](6, 2) NULL,
	[Headway_Minutes] [int] NULL,
	[Data_Status] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Route_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Routes]  WITH CHECK ADD  CONSTRAINT [FK_Routes_DestinationDistrict] FOREIGN KEY([Destination_District])
REFERENCES [dbo].[Districts] ([District_ID])
GO
ALTER TABLE [dbo].[Routes] CHECK CONSTRAINT [FK_Routes_DestinationDistrict]
GO
ALTER TABLE [dbo].[Routes]  WITH CHECK ADD  CONSTRAINT [FK_Routes_OriginDistrict] FOREIGN KEY([Origin_District])
REFERENCES [dbo].[Districts] ([District_ID])
GO
ALTER TABLE [dbo].[Routes] CHECK CONSTRAINT [FK_Routes_OriginDistrict]
GO
