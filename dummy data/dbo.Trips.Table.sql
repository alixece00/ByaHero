USE [ByaHero_DummyData]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Trips](
	[Trip_ID] [nvarchar](10) NOT NULL,
	[Route_ID] [nvarchar](10) NOT NULL,
	[Trip_Headsign] [nvarchar](200) NULL,
	[Direction] [nvarchar](20) NOT NULL,
	[Shape_ID] [nvarchar](10) NULL,
PRIMARY KEY CLUSTERED 
(
	[Trip_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Trips]  WITH CHECK ADD  CONSTRAINT [FK_Trips_Routes] FOREIGN KEY([Route_ID])
REFERENCES [dbo].[Routes] ([Route_ID])
GO
ALTER TABLE [dbo].[Trips] CHECK CONSTRAINT [FK_Trips_Routes]
GO
