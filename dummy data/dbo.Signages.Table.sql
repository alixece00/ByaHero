USE [ByaHero_DummyData]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Signages](
	[Signage_ID] [nvarchar](10) NOT NULL,
	[Route_ID] [nvarchar](10) NOT NULL,
	[Signage_Text] [nvarchar](500) NOT NULL,
	[Direction] [nvarchar](20) NOT NULL,
	[Is_Primary] [bit] NOT NULL,
	[Data_Status] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Signage_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Signages]  WITH CHECK ADD  CONSTRAINT [FK_Signages_Routes] FOREIGN KEY([Route_ID])
REFERENCES [dbo].[Routes] ([Route_ID])
GO
ALTER TABLE [dbo].[Signages] CHECK CONSTRAINT [FK_Signages_Routes]
GO
