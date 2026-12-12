USE [ByaHero_DummyData]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Trip_Stops](
	[Trip_ID] [nvarchar](10) NOT NULL,
	[Stop_Sequence] [int] NOT NULL,
	[Stop_ID] [nvarchar](10) NOT NULL,
 CONSTRAINT [PK_Trip_Stops] PRIMARY KEY CLUSTERED 
(
	[Trip_ID] ASC,
	[Stop_Sequence] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Trip_Stops]  WITH CHECK ADD  CONSTRAINT [FK_Trip_Stops_Stops] FOREIGN KEY([Stop_ID])
REFERENCES [dbo].[Stops] ([Stop_ID])
GO
ALTER TABLE [dbo].[Trip_Stops] CHECK CONSTRAINT [FK_Trip_Stops_Stops]
GO
ALTER TABLE [dbo].[Trip_Stops]  WITH CHECK ADD  CONSTRAINT [FK_Trip_Stops_Trips] FOREIGN KEY([Trip_ID])
REFERENCES [dbo].[Trips] ([Trip_ID])
GO
ALTER TABLE [dbo].[Trip_Stops] CHECK CONSTRAINT [FK_Trip_Stops_Trips]
GO
