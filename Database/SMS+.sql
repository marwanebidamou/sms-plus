USE [master]
GO
/****** Object:  Database [SMS+]    Script Date: 3/16/2017 1:54:44 PM ******/
CREATE DATABASE [SMS+]
GO
USE [SMS+]
/****** Object:  UserDefinedFunction [dbo].[date_age]    Script Date: 3/16/2017 1:54:45 PM ******/
GO
Create function [dbo].[date_age](@date date)
 Returns int
  As  
  Begin
	 Return DateDiff (Year, @date, GetDate())
End 
GO
/****** Object:  UserDefinedFunction [dbo].[getPhoneByID]    Script Date: 3/16/2017 1:54:45 PM ******/

GO

CREATE function [dbo].[getPhoneByID]
(@id int)
RETURNS NVARCHAR(20)
as
begin
declare @p nvarchar(20)
select @p=Contact.ContactPhone from Contact where Contact.ContactID=@id
if (@p is null)
begin
return null
end
return @p
end
GO
/****** Object:  UserDefinedFunction [dbo].[udf_ValFormatPhone]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[udf_ValFormatPhone] (@phone NVARCHAR(255))
RETURNS NVARCHAR(255)
AS
BEGIN--function
if (@phone is null)
begin
	return null
end
	declare @i int, @repCount int
	declare @current_char char(1)
	declare @phone_new varchar(50)
	set @phone_new = rtrim(ltrim(@phone))
	set @phone_new =REPLACE(@phone_new,' ','')
	
	if left(@phone_new,4) = '+212'
		set @phone_new = REPLACE(@phone_new,'+212','00212')
	else if left(@phone_new,3) = '212'
		set @phone_new = REPLACE(@phone_new,'212','00212')
	else if left(@phone_new,2) = '06'
		set @phone_new = STUFF(@phone_new, 1, 2, '002126')
	


	--00212 X XX XX XX XX
	if isnumeric(@phone_new) = 1 and len(@phone_new) = 14 
		set @phone_new =
			substring(@phone_new, 1,5) + ' ' + 
			substring(@phone_new, 6,1) + ' ' + 
			substring(@phone_new, 7,2) + ' ' + 
			substring(@phone_new, 9,2) + ' ' +
			substring(@phone_new, 11,2)+ ' '+
			SUBSTRING(@phone_new,13,2)
	else
		set @phone_new = 'invalid entry'

	return @phone_new
END --function
GO
/****** Object:  UserDefinedFunction [dbo].[udf_ValidateEmail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create FUNCTION [dbo].[udf_ValidateEmail] (@email nvarchar(100))
RETURNS bit
AS
begin
return
(
select 
	Case 
		--When 	@Email is null then 0	                	--NULL Email is invalid
		When	charindex(' ', @email) 	<> 0 or		--Check for invalid character
				charindex('/', @email) 	<> 0 or --Check for invalid character
				charindex(':', @email) 	<> 0 or --Check for invalid character
				charindex(';', @email) 	<> 0 then 0 --Check for invalid character
		When len(@Email)-1 <= charindex('.', @Email) then 0--check for '%._' at end of string
		When 	@Email like '%@%@%'or 
				@Email Not Like '%@%.%'  then 0--Check for duplicate @ or invalid format
		Else 1
	END
)
end
GO
/****** Object:  Table [dbo].[Contact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Contact](
	[ContactID] [int] IDENTITY(1,1) NOT NULL,
	[ContactFName] [nvarchar](300) NOT NULL,
	[ContactLName] [nvarchar](300) NOT NULL,
	[ContactMail] [nvarchar](100) NULL,
	[ContactPhone] [nvarchar](20) NULL,
	[ContactAddress] [nvarchar](500) NULL,
	[ContactCity] [nvarchar](100) NULL,
	[ContactCountry] [nvarchar](100) NULL,
	[DateOfBirthContact] [date] NULL
) ON [PRIMARY]

GO
/****** Object:  View [dbo].[V_Contact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[V_Contact]
AS
SELECT        TOP (100) PERCENT ContactID AS ID, ContactFName AS [First Name], ContactLName AS [Last Name], ContactMail AS Email, ContactPhone AS [Number Phone], 
                         ContactAddress AS Address, ContactCity AS City, ContactCountry AS Country, DateOfBirthContact AS [Date Of Birth]
FROM            dbo.Contact
ORDER BY ID
GO
/****** Object:  Table [dbo].[Segment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Segment](
	[SegmentID] [int] IDENTITY(1,1) NOT NULL,
	[SegmentName] [nvarchar](250) NOT NULL,
	[DateOfCreation] [datetime] NOT NULL
) ON [PRIMARY]

GO
/****** Object:  View [dbo].[V_Segment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[V_Segment]
AS
SELECT        TOP (100) PERCENT SegmentID AS ID, SegmentName AS Name, DateOfCreation AS [Date Of Creation]
FROM            dbo.Segment
ORDER BY ID

GO
/****** Object:  Table [dbo].[Company]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Company](
	[CompanyID] [int] IDENTITY(1,1) NOT NULL,
	[CompanyName] [nvarchar](250) NOT NULL,
	[DateOfCreation] [datetime] NOT NULL
) ON [PRIMARY]

GO
/****** Object:  View [dbo].[V_Company]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[V_Company]
AS
SELECT        TOP (100) PERCENT CompanyID AS [Company ID], CompanyName AS [Company Name], DateOfCreation AS [Date Of Creation]
FROM            dbo.Company
ORDER BY [Company ID]

GO
/****** Object:  Table [dbo].[User]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[User](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[UserFName] [nvarchar](500) NOT NULL,
	[UserLName] [nvarchar](500) NOT NULL,
	[UserLogin] [nvarchar](200) NOT NULL,
	[UserPassword] [binary](64) NOT NULL,
	[Admin] [bit] NOT NULL,
	[Active] [bit] NOT NULL
) ON [PRIMARY]

GO
/****** Object:  View [dbo].[V_User]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[V_User]
AS
SELECT        TOP (100) PERCENT UserId AS [User ID], UserFName AS [First Name], UserLName AS [Last Name], UserLogin AS Login, Admin, Active
FROM            dbo.[User]
ORDER BY [User ID]

GO
/****** Object:  UserDefinedFunction [dbo].[abc]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 Create function [dbo].[abc]()
 Returns table
  As  
	 Return select * from V_Contact
GO
/****** Object:  Table [dbo].[Sms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sms](
	[SmsID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[SmsSubject] [nvarchar](500) NULL,
	[SmsText] [nvarchar](2000) NULL,
	[DateOfCreation] [datetime] NOT NULL,
	[PhoneNumber] [nvarchar](20) NOT NULL
) ON [PRIMARY]

GO
/****** Object:  View [dbo].[V_Sms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create View [dbo].[V_Sms]
as
SELECT        UserID AS [User ID], SmsSubject AS Subject, SmsText AS [Sms Text], DateOfCreation AS [Date of sending], PhoneNumber AS [Phone Number]
FROM            dbo.Sms
GO
/****** Object:  View [dbo].[V_UserDD]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create View [dbo].[V_UserDD]
as
SELECT        UserId AS ID, UserFName + ' ' + UserLName AS FullName, UserLogin
FROM            dbo.[User]
GO
/****** Object:  Table [dbo].[Mail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Mail](
	[MailID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[MailSubject] [nvarchar](500) NULL,
	[MailBody] [nvarchar](max) NULL,
	[DateOfCreation] [datetime] NOT NULL,
	[EmailAdress] [nvarchar](20) NOT NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
/****** Object:  View [dbo].[V_Mail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

Create View [dbo].[V_Mail]
as
SELECT        UserID AS [User ID], MailSubject AS Subject, MailBody AS [Mail Body], DateOfCreation AS [Date of sending], EmailAdress AS [Email Adress]
FROM            dbo.Mail
GO
/****** Object:  Table [dbo].[ConcernMail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ConcernMail](
	[CompanyID] [int] NOT NULL,
	[SendingMailId] [int] NOT NULL,
 CONSTRAINT [PK_ConcernMail] PRIMARY KEY CLUSTERED 
(
	[CompanyID] ASC,
	[SendingMailId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[ConcernSms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ConcernSms](
	[CompanyID] [int] NOT NULL,
	[SendingSmsId] [int] NOT NULL,
 CONSTRAINT [PK_ConcernSms] PRIMARY KEY CLUSTERED 
(
	[CompanyID] ASC,
	[SendingSmsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[Contain]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Contain](
	[SegmentID] [int] NOT NULL,
	[ContactID] [int] NOT NULL,
 CONSTRAINT [PK_Contain] PRIMARY KEY CLUSTERED 
(
	[SegmentID] ASC,
	[ContactID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[SendingMail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SendingMail](
	[SendingMailId] [int] IDENTITY(1,1) NOT NULL,
	[MailID] [int] NOT NULL,
	[ContactID] [int] NOT NULL,
	[SendingDate] [datetime] NOT NULL
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[SendingSms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SendingSms](
	[SendingSmsId] [int] IDENTITY(1,1) NOT NULL,
	[SmsID] [int] NOT NULL,
	[ContactID] [int] NOT NULL,
	[SendingDate] [datetime] NOT NULL
) ON [PRIMARY]

GO
/****** Object:  Index [PK_Company]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[Company] ADD  CONSTRAINT [PK_Company] PRIMARY KEY NONCLUSTERED 
(
	[CompanyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__Company__9BCE05DCDB1FB785]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[Company] ADD UNIQUE NONCLUSTERED 
(
	[CompanyName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [PK_Contact]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[Contact] ADD  CONSTRAINT [PK_Contact] PRIMARY KEY NONCLUSTERED 
(
	[ContactID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [PK_Mail]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[Mail] ADD  CONSTRAINT [PK_Mail] PRIMARY KEY NONCLUSTERED 
(
	[MailID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [PK_Segment]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[Segment] ADD  CONSTRAINT [PK_Segment] PRIMARY KEY NONCLUSTERED 
(
	[SegmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__Segment__6D9761D3067DB992]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[Segment] ADD UNIQUE NONCLUSTERED 
(
	[SegmentName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [PK_SendingMail]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[SendingMail] ADD  CONSTRAINT [PK_SendingMail] PRIMARY KEY NONCLUSTERED 
(
	[SendingMailId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [PK_SendingSms]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[SendingSms] ADD  CONSTRAINT [PK_SendingSms] PRIMARY KEY NONCLUSTERED 
(
	[SendingSmsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [PK_Sms]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[Sms] ADD  CONSTRAINT [PK_Sms] PRIMARY KEY NONCLUSTERED 
(
	[SmsID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [PK_User]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[User] ADD  CONSTRAINT [PK_User] PRIMARY KEY NONCLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON

GO
/****** Object:  Index [UQ__User__7F8E8D5E3E4AB9B6]    Script Date: 3/16/2017 1:54:45 PM ******/
ALTER TABLE [dbo].[User] ADD UNIQUE NONCLUSTERED 
(
	[UserLogin] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Company] ADD  DEFAULT (getdate()) FOR [DateOfCreation]
GO
ALTER TABLE [dbo].[Mail] ADD  DEFAULT (getdate()) FOR [DateOfCreation]
GO
ALTER TABLE [dbo].[Segment] ADD  DEFAULT (getdate()) FOR [DateOfCreation]
GO
ALTER TABLE [dbo].[SendingMail] ADD  DEFAULT (getdate()) FOR [SendingDate]
GO
ALTER TABLE [dbo].[SendingSms] ADD  DEFAULT (getdate()) FOR [SendingDate]
GO
ALTER TABLE [dbo].[Sms] ADD  DEFAULT (getdate()) FOR [DateOfCreation]
GO
ALTER TABLE [dbo].[ConcernMail]  WITH CHECK ADD  CONSTRAINT [FK_ConcernMail_Company] FOREIGN KEY([CompanyID])
REFERENCES [dbo].[Company] ([CompanyID])
GO
ALTER TABLE [dbo].[ConcernMail] CHECK CONSTRAINT [FK_ConcernMail_Company]
GO
ALTER TABLE [dbo].[ConcernMail]  WITH CHECK ADD  CONSTRAINT [FK_ConcernMail_SendingMail] FOREIGN KEY([SendingMailId])
REFERENCES [dbo].[SendingMail] ([SendingMailId])
GO
ALTER TABLE [dbo].[ConcernMail] CHECK CONSTRAINT [FK_ConcernMail_SendingMail]
GO
ALTER TABLE [dbo].[ConcernSms]  WITH CHECK ADD  CONSTRAINT [FK_ConcernSms_Company] FOREIGN KEY([CompanyID])
REFERENCES [dbo].[Company] ([CompanyID])
GO
ALTER TABLE [dbo].[ConcernSms] CHECK CONSTRAINT [FK_ConcernSms_Company]
GO
ALTER TABLE [dbo].[ConcernSms]  WITH CHECK ADD  CONSTRAINT [FK_ConcernSms_SendingSms] FOREIGN KEY([SendingSmsId])
REFERENCES [dbo].[SendingSms] ([SendingSmsId])
GO
ALTER TABLE [dbo].[ConcernSms] CHECK CONSTRAINT [FK_ConcernSms_SendingSms]
GO
ALTER TABLE [dbo].[Contain]  WITH CHECK ADD  CONSTRAINT [FK_Contain_Contact] FOREIGN KEY([ContactID])
REFERENCES [dbo].[Contact] ([ContactID])
GO
ALTER TABLE [dbo].[Contain] CHECK CONSTRAINT [FK_Contain_Contact]
GO
ALTER TABLE [dbo].[Contain]  WITH CHECK ADD  CONSTRAINT [FK_Contain_Segment] FOREIGN KEY([SegmentID])
REFERENCES [dbo].[Segment] ([SegmentID])
GO
ALTER TABLE [dbo].[Contain] CHECK CONSTRAINT [FK_Contain_Segment]
GO
ALTER TABLE [dbo].[Mail]  WITH CHECK ADD  CONSTRAINT [FK_Mail_User] FOREIGN KEY([UserID])
REFERENCES [dbo].[User] ([UserId])
GO
ALTER TABLE [dbo].[Mail] CHECK CONSTRAINT [FK_Mail_User]
GO
ALTER TABLE [dbo].[SendingMail]  WITH CHECK ADD  CONSTRAINT [FK_SendingMail_Contact] FOREIGN KEY([ContactID])
REFERENCES [dbo].[Contact] ([ContactID])
GO
ALTER TABLE [dbo].[SendingMail] CHECK CONSTRAINT [FK_SendingMail_Contact]
GO
ALTER TABLE [dbo].[SendingMail]  WITH CHECK ADD  CONSTRAINT [FK_SendingMail_Sms] FOREIGN KEY([MailID])
REFERENCES [dbo].[Mail] ([MailID])
GO
ALTER TABLE [dbo].[SendingMail] CHECK CONSTRAINT [FK_SendingMail_Sms]
GO
ALTER TABLE [dbo].[SendingSms]  WITH CHECK ADD  CONSTRAINT [FK_SendingSms_Contact] FOREIGN KEY([ContactID])
REFERENCES [dbo].[Contact] ([ContactID])
GO
ALTER TABLE [dbo].[SendingSms] CHECK CONSTRAINT [FK_SendingSms_Contact]
GO
ALTER TABLE [dbo].[SendingSms]  WITH CHECK ADD  CONSTRAINT [FK_SendingSms_Sms] FOREIGN KEY([SmsID])
REFERENCES [dbo].[Sms] ([SmsID])
GO
ALTER TABLE [dbo].[SendingSms] CHECK CONSTRAINT [FK_SendingSms_Sms]
GO
ALTER TABLE [dbo].[Sms]  WITH CHECK ADD  CONSTRAINT [FK_Sms_User] FOREIGN KEY([UserID])
REFERENCES [dbo].[User] ([UserId])
GO
ALTER TABLE [dbo].[Sms] CHECK CONSTRAINT [FK_Sms_User]
GO
/****** Object:  StoredProcedure [dbo].[AddCompany]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddCompany]
(
@CompanyName nvarchar(250)
)
as
Begin
	If (exists (select * from Company where Company.CompanyName=@CompanyName))
		begin
			select 1 -- 1 : Name Already in table				
		end
	else
		Begin
			BEGIN TRAN
			BEGIN TRY
			
			
				INSERT INTO Company (CompanyName)
				Values (@CompanyName)
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				select 2	-- 2 : Unknow error
			END CATCH
				select 0	-- 0 : All right
		End
End
GO
/****** Object:  StoredProcedure [dbo].[AddConcernMail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddConcernMail]
(
@CompanyID int,
@SendingMailID int
)
as
Begin
		BEGIN TRAN
		IF (Exists(select * from Company where Company.CompanyID=@CompanyID) 
		and Exists (Select * from SendingMail where SendingMail.SendingMailId=@SendingMailID))
		begin
			BEGIN TRY

				INSERT INTO ConcernMail(CompanyID, SendingMailId)
				Values (@CompanyID, @SendingMailID)
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				select 1	-- 3 : Unknow error
			END CATCH
				select 0	-- 4 : All right
		end
		ELSE
			select 2	-- non exists parametres
		
End
GO
/****** Object:  StoredProcedure [dbo].[AddConcernSms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddConcernSms]
(
@CompanyID int,
@SendingSmsID int
)
as
Begin
		BEGIN TRAN
		IF (Exists(select * from Company where Company.CompanyID=@CompanyID) 
		and Exists (Select * from SendingSms where SendingSms.SendingSmsId=@SendingSmsID))
		begin
			BEGIN TRY

				INSERT INTO ConcernSms(CompanyID, SendingSmsId)
				Values (@CompanyID, @SendingSmsID)
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				select 1	-- 3 : Unknow error
			END CATCH
				select 0	-- 4 : All right
		end
		ELSE
			select 2	-- non exists parametres
		
End
GO
/****** Object:  StoredProcedure [dbo].[AddContact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AddContact]
(
@ContactFName nvarchar(300),
@ContactLName nvarchar(300),
@ContactMail nvarchar(100),
@ContactPhone nvarchar(20),
@ContactAddress nvarchar(500),
@ContactCity nvarchar(100),
@ContactCountry nvarchar(100),
@DateOfBirthContact date
)
-- 1 : Invalid phone number
-- 2 : Invalid email
-- 5 : Contact mail already in databases
-- 4 : Contact phone already in databases
-- 3 : Unknow error
-- 0 : All right
--set @ContactFName=UPPER(LEFT(@ContactFName,1))+LOWER(SUBSTRING(@ContactFName,2,LEN(@ContactFName)))
as
Begin
	--Number Phone Problems
	if ((dbo.udf_ValFormatPhone (@ContactPhone)='invalid entry'))
		begin
			select 1
			return
		end
	else if (exists (select * from Contact where Contact.ContactPhone=dbo.udf_ValFormatPhone (@ContactPhone)) and @ContactPhone is not null)
		begin
			select 4
			return
		end
	else
		begin
			set @ContactPhone=dbo.udf_ValFormatPhone (@ContactPhone)
		end
	--Email Addredd Problems
	if ((dbo.[udf_ValidateEmail](@ContactMail)=0))
		begin
			select 2
			return
		end
	else if (@ContactMail is not null and exists (select * from Contact where Contact.ContactMail=@ContactMail))
		begin
		select 5
		return
		end
	----------------------
	BEGIN TRAN
		BEGIN TRY
		set @ContactFName=UPPER(LEFT(@ContactFName,1))+LOWER(SUBSTRING(@ContactFName,2,LEN(@ContactFName)))
		set @ContactLName=UPPER(@ContactLName)
		set @ContactMail=LOWER(@ContactMail)
		set @ContactCity=UPPER(LEFT(@ContactCity,1))+LOWER(SUBSTRING(@ContactCity,2,LEN(@ContactCity)))
		set @ContactCountry=UPPER(LEFT(@ContactCountry,1))+LOWER(SUBSTRING(@ContactCountry,2,LEN(@ContactCountry)))

				INSERT INTO Contact (ContactFName,ContactLName,ContactMail,ContactPhone,ContactAddress,ContactCity,ContactCountry,DateOfBirthContact)
					Values (@ContactFName,@ContactLName,@ContactMail,@ContactPhone,@ContactAddress,@ContactCity,@ContactCountry,@DateOfBirthContact)
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 3
			return
		END CATCH
			select 0
End

GO
/****** Object:  StoredProcedure [dbo].[AddContain]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddContain]
(
@SegmentID int,
@ContactID int
)
as
Begin
		BEGIN TRAN
		IF (Exists(select * from Segment where Segment.SegmentID=@SegmentID) 
		and Exists (Select * from Contact where Contact.ContactID=@ContactID))
		begin
			BEGIN TRY

				INSERT INTO Contain(SegmentID, ContactID)
				Values (@SegmentID, @ContactID)
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				Select 1	-- 1 : Unknow error
			END CATCH
				Select 0	-- 0 : All right
		end
		ELSE
			Select 2	-- 2 : Contact or Segment non exists
		
End
GO
/****** Object:  StoredProcedure [dbo].[AddMail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddMail]
(
   @UserID        int,
   @MailSubject                NVARCHAR(500),
   @MailBody                 NVARCHAR(MAX),
   @EmailAdress       NVARCHAR(20),
   @ContactID	int,
   @CompanyID	int
   
)
as
Begin

		BEGIN TRAN
		BEGIN TRY
			INSERT INTO Mail(UserID,MailSubject,MailBody,EmailAdress)
			Values (@UserID,@MailSubject,@MailBody,@EmailAdress)
			Declare @MailId int
			set @MailId=SCOPE_IDENTITY()
			INSERT INTO SendingMail (MailID,ContactID) VALUES (@MailId,@ContactID)
			if (@CompanyID>0)
			begin
				Declare @SendingMailID int
				set @SendingMailID=SCOPE_IDENTITY()
				Insert into ConcernMail(CompanyID,SendingMailId) Values (@CompanyID,@SendingMailID)
			end
			

			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			Select 1	-- 1 : Unknow error
		END CATCH
			Select 0	-- 0 : All right
End
GO
/****** Object:  StoredProcedure [dbo].[AddSegment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AddSegment]
(
@SegmentName nvarchar(250)
)
as
Begin
		IF (Exists (select * from Segment Where Segment.SegmentName=@SegmentName))
			begin
				Select 1 -- 1 : Name Already in table
			end
		ELSE
			Begin		
				BEGIN TRAN
				BEGIN TRY				
					INSERT INTO Segment(SegmentName)
					Values (@SegmentName)
					COMMIT TRAN
				END TRY
				BEGIN CATCH
					ROLLBACK TRAN
					Select 2	-- 2 : Unknow error
				END CATCH
					Select 0	-- 0 : All right
			End
End

GO
/****** Object:  StoredProcedure [dbo].[AddSms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddSms]
(
   @UserID        int                  ,
   @SmsSubject                NVARCHAR(500)         ,
   @SmsText                 NVARCHAR(2000)        ,
   @PhoneNumber        NVARCHAR(20)    ,
   @ContactId int,
   @CompanyID int
)
as
Begin

		BEGIN TRAN
		BEGIN TRY
			INSERT INTO Sms(UserID, SmsSubject, SmsText, PhoneNumber)
			Values (@UserID, @SmsSubject, @SmsText, @PhoneNumber)
			Declare @SmsId int
			set @SmsId=SCOPE_IDENTITY()
			INSERT INTO SendingSms(SmsID,ContactID) VALUES (@SmsId,@ContactID)
			If (@CompanyID>0)
			begin
				Declare @SendingSmsID int
				set @SendingSmsID=SCOPE_IDENTITY()
				Insert into ConcernSms (CompanyID,SendingSmsId)Values (@CompanyID,@SendingSmsID)
			end
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			Select 1	-- 1 : Unknow error
		END CATCH
			Select 0	-- 0 : All right
End
GO
/****** Object:  StoredProcedure [dbo].[AddUser]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddUser]
(
   @UserFName                 NVARCHAR(500)         ,
   @UserLName              NVARCHAR(500)        ,
   @UserLogin              NVARCHAR(200)         ,
   @UserPassword              Nvarchar(50) 		,
   @Admin       bit               ,
   @Active                bit			
)
as
Begin
		If (Exists (Select * from [User] Where [User].UserLogin=@UserLogin))
		select 1	-- 1 : User Already in database
		else
		begin
		BEGIN TRAN
		BEGIN TRY
			INSERT INTO [User] (UserFName, UserLName, UserLogin, UserPassword, [Admin], Active)
			Values (@UserFName, @UserLName, @UserLogin, HASHBYTES('SHA2_512', @UserPassword), @Admin, @Active)
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 2	-- 2 : Unknow error
		END CATCH
			select 0	-- 0 : All right
			end
End
GO
/****** Object:  StoredProcedure [dbo].[DeleteAllContactsSegment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create proc [dbo].[DeleteAllContactsSegment]
(@SegmentID int)
as
begin
	delete from Contain where Contain.SegmentID=@SegmentID
end
GO
/****** Object:  StoredProcedure [dbo].[DeleteCompany]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[DeleteCompany]
(
@CompanyID int
)
as
Begin
	If (exists (select * from ConcernMail where ConcernMail.CompanyID=@CompanyID) or  (exists (select * from ConcernMail where ConcernMail.CompanyID=@CompanyID)))
		select 1 -- 1 --Company have a Mail or an Sms
	else
	begin
		BEGIN TRAN
		BEGIN TRY
				Delete from Company Where Company.CompanyID=@CompanyID
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 2	-- 2 : Unknow error
		END CATCH
			select 0	-- 0 : All right
	end
End
GO
/****** Object:  StoredProcedure [dbo].[DeleteConcernMail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[DeleteConcernMail]
(
@CompanyID int,
@SendingMailID int
)
as
Begin
		IF (Exists(select * from Company where Company.CompanyID=@CompanyID) 
		and Exists (Select * from SendingMail where SendingMail.SendingMailId=@SendingMailID))
		begin
			BEGIN TRAN
			BEGIN TRY
					Delete from ConcernMail Where ConcernMail.CompanyID=@CompanyID and ConcernMail.SendingMailId=@SendingMailID
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				select 1	-- 3 : Unknow error
			END CATCH
				select 0	-- 1 : All right
		end
		ELSE
		begin
			select 2	-- non exist parametres
		end
End

GO
/****** Object:  StoredProcedure [dbo].[DeleteConcernSms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DeleteConcernSms]
(
@CompanyID int,
@SendingSmsID int
)
as
Begin
		IF (Exists(select * from Company where Company.CompanyID=@CompanyID) 
		and Exists (Select * from SendingSms where SendingSms.SendingSmsId=@SendingSmsID))
		begin
			BEGIN TRAN
			BEGIN TRY
					Delete from ConcernSms Where ConcernSms.CompanyID=@CompanyID and ConcernSms.SendingSmsId=@SendingSmsID
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				select 1	-- 3 : Unknow error
			END CATCH
				select 0	-- 1 : All right
		end
		ELSE
		begin
			return 2	-- non exist parametres
		end
End


GO
/****** Object:  StoredProcedure [dbo].[DeleteContact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DeleteContact]
(
@ContactID int
)
as
Begin
		BEGIN TRAN
		BEGIN TRY
				Delete from Contain Where Contain.ContactID=@ContactID
				Delete from Contact Where Contact.ContactID=@ContactID
				
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 1	-- 1 : Unknow error
		END CATCH
			select 0	-- 0 : All right
End
GO
/****** Object:  StoredProcedure [dbo].[DeleteContain]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[DeleteContain]
(
@SegmentID int,
@ContactID int
)
as
Begin
		IF (Exists(select * from Segment where Segment.SegmentID=@SegmentID) 
		and Exists (Select * from Contact where Contact.ContactID=@ContactID))
		begin
			BEGIN TRAN
			BEGIN TRY
					Delete from Contain Where Contain.ContactID=@ContactID and Contain.SegmentID=@SegmentID
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				Select 1	-- 1 : Unknow error
			END CATCH
				Select 0	-- 0 : All right
		end
		ELSE
		begin
			Select 2	-- 2 : non exist segment or contact
		end
End


GO
/****** Object:  StoredProcedure [dbo].[DeleteSegment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DeleteSegment]
(
@SegmentID int
)
as
Begin

		If (exists (select * from Contain Where Contain.SegmentID=@SegmentID))
				begin
					select 1 -- 1 ; Segment contain contacts
					return
				end

			BEGIN TRAN
			BEGIN TRY
					Delete from Segment Where Segment.SegmentID=@SegmentID
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN
				select 2	-- 2 : Unknow error
			END CATCH
				select 0	-- 0 : All right

End


GO
/****** Object:  StoredProcedure [dbo].[DeleteUser]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DeleteUser]
(
@UserId int
)
as
Begin
		BEGIN TRAN
		BEGIN TRY
				Delete from [User] Where [User].UserId=@UserId
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 1	-- 1 : Unknow error
		END CATCH
			select 0	-- 0 : All right
End
GO
/****** Object:  StoredProcedure [dbo].[GetAllCompany]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[GetAllCompany]
As
begin
select * from [V_Company]
end

GO
/****** Object:  StoredProcedure [dbo].[GetAllContact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[GetAllContact]
As
begin
select * from V_Contact
end
GO
/****** Object:  StoredProcedure [dbo].[GetAllSegment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[GetAllSegment]
As
begin
select * from [V_Segment]
end
GO
/****** Object:  StoredProcedure [dbo].[GetAllUsers]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[GetAllUsers]
as
begin
	select * from [V_User]
end
GO
/****** Object:  StoredProcedure [dbo].[GetContactById]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Proc [dbo].[GetContactById]
(
@ContactId int
)
As
Begin
	Select * from V_Contact Where ID=@ContactId
end
GO
/****** Object:  StoredProcedure [dbo].[GetContactOfSegment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Proc [dbo].[GetContactOfSegment]
(
@SegmentID int
)
as
begin
	select V_contact.* from V_contact,Contain Where V_contact.ID=Contain.ContactID and Contain.SegmentID=@SegmentID
end
GO
/****** Object:  StoredProcedure [dbo].[GetSegmentById]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[GetSegmentById]
(
@SegmentID int
)
As
Begin
	Select * from [V_Segment] Where ID=@SegmentID
end
GO
/****** Object:  StoredProcedure [dbo].[GetSegmentOfContact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[GetSegmentOfContact]
(
@ContactID int
)
as
begin
	select V_Segment.* from V_Segment,V_contact,Contain Where V_contact.ID=@ContactID and Contain.SegmentID=V_Segment.ID
end

GO
/****** Object:  StoredProcedure [dbo].[SearchCompany]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[SearchCompany]
(@val nvarchar(250))
as
begin
	select * from V_Company where V_Company.[Company Name] like '%'+@val+'%'
end
GO
/****** Object:  StoredProcedure [dbo].[SearchContact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Proc [dbo].[SearchContact]
(
@var nvarchar(200)
)
as
begin
select * from V_Contact Where  [First Name] like '%'+@var+'%' or [Last Name] like '%'+@var+'%' or Email like '%'+@var+'%' or [Number Phone] like '%'+@var+'%' or [Address] like '%'+@var+'%' or City like '%'+@var+'%' or Country like '%'+@var+'%'
end

GO
/****** Object:  StoredProcedure [dbo].[SearchContactBySeg]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Proc [dbo].[SearchContactBySeg]
(
@var nvarchar(200),
@SegmentId int
)
as
begin
if (@SegmentId is not null)
begin
	select V_Contact.* from V_Contact,Segment,Contain Where ([First Name] like '%'+@var+'%' or [Last Name] like '%'+@var+'%' or Email like '%'+@var+'%' or [Number Phone] like '%'+@var+'%' or [Address] like '%'+@var+'%' or City like '%'+@var+'%' or Country like '%'+@var+'%')
	and V_Contact.ID=Contain.ContactID and Contain.SegmentID like @SegmentId and Segment.SegmentID=@SegmentId
end
else
begin
select * from V_Contact Where ([First Name] like '%'+@var+'%' or [Last Name] like '%'+@var+'%' or Email like '%'+@var+'%' or [Number Phone] like '%'+@var+'%' or [Address] like '%'+@var+'%' or City like '%'+@var+'%' or Country like '%'+@var+'%')
end
end

GO
/****** Object:  StoredProcedure [dbo].[SearchMail]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create proc [dbo].[SearchMail]
(@val nvarchar(100),
@mail nvarchar(20),
@userID int)
as
begin
if (@userID=-1)
select * from V_Mail where (V_Mail.[Subject] like  '%'+@val+'%' or V_Mail.[Mail Body] like  '%'+@val+'%' ) and (V_Mail.[Email Adress] like '%'+@mail+'%')
else
select * from V_Mail where (V_Mail.[Subject] like  '%'+@val+'%' or V_Mail.[Mail Body] like  '%'+@val+'%' ) and (V_Mail.[Email Adress] like '%'+@mail+'%') and V_Mail.[User ID]=@userID
end


GO
/****** Object:  StoredProcedure [dbo].[SearchSegment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Proc [dbo].[SearchSegment]
(@val nvarchar(250))
as
begin
	select * from V_Segment where V_Segment.[Name] like '%'+@val+'%'
end
GO
/****** Object:  StoredProcedure [dbo].[SearchSms]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create proc [dbo].[SearchSms]
(@val nvarchar(100),
@tel nvarchar(20),
@userID int)
as
begin
if (@userID=-1)
select * from V_Sms where (V_Sms.[Subject] like  '%'+@val+'%' or V_Sms.[Sms Text] like  '%'+@val+'%' ) and (V_Sms.[Phone Number] like '%'+@tel+'%')
else
select * from V_Sms where (V_Sms.[Subject] like  '%'+@val+'%' or V_Sms.[Sms Text] like  '%'+@val+'%' ) and (V_Sms.[Phone Number] like '%'+@tel+'%') and V_Sms.[User ID]=@userID
end
GO
/****** Object:  StoredProcedure [dbo].[UpdateCompany]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[UpdateCompany]
(
@CompanyID int,
@CompanyName nvarchar(250)
)
as
Begin
	if exists ( select * from Company where Company.CompanyID!=@CompanyID and CompanyName=@CompanyName)
	begin
		select 2	-- 2:name already in database
		return
	end
		BEGIN TRAN
		BEGIN TRY
			UPDATE Company Set CompanyName=@CompanyName
			Where CompanyID=@CompanyID
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 1	-- 1 : Unknow error
		END CATCH
			select 0	-- 0 : All right
End
GO
/****** Object:  StoredProcedure [dbo].[UpdateContact]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
------------------------------------------------------------------
CREATE PROCEDURE [dbo].[UpdateContact]
(
@ContactID int,
@ContactFName nvarchar(300),
@ContactLName nvarchar(300),
@ContactMail nvarchar(100),
@ContactPhone nvarchar(20),
@ContactAddress nvarchar(500),
@ContactCity nvarchar(100),
@ContactCountry nvarchar(100),
@DateOfBirthContact date
)
as
Begin
if ((dbo.udf_ValFormatPhone (@ContactPhone)='invalid entry'))
		begin
			select 1
			return
		end
	else if (exists (select * from Contact where Contact.ContactPhone=dbo.udf_ValFormatPhone (@ContactPhone)  and Contact.ContactID != @ContactID)
	 and @ContactPhone is not null)
		begin
			select 4
			return
		end
	else
		begin
			set @ContactPhone=dbo.udf_ValFormatPhone (@ContactPhone)
		end
	--Email Addredd Problems
	if ((dbo.[udf_ValidateEmail](@ContactMail)=0))
		begin
			select 2
			return
		end
	else if (exists (select * from Contact where Contact.ContactMail=@ContactMail  and Contact.ContactID != @ContactID)
	 and @ContactMail is not null)
		begin
		select 5
		return
		end
		BEGIN TRAN
		BEGIN TRY
		set @ContactFName=UPPER(LEFT(@ContactFName,1))+LOWER(SUBSTRING(@ContactFName,2,LEN(@ContactFName)))
		set @ContactLName=UPPER(@ContactLName)
		set @ContactMail=LOWER(@ContactMail)
		set @ContactCity=UPPER(LEFT(@ContactCity,1))+LOWER(SUBSTRING(@ContactCity,2,LEN(@ContactCity)))
		set @ContactCountry=UPPER(LEFT(@ContactCountry,1))+LOWER(SUBSTRING(@ContactCountry,2,LEN(@ContactCountry)))

			UPDATE Contact Set ContactFName=@ContactFName,
			ContactLName=@ContactLName,ContactMail=@ContactMail,ContactPhone=[dbo].[udf_ValFormatPhone](@ContactPhone),
			ContactAddress=@ContactAddress,ContactCity=@ContactCity,ContactCountry=@ContactCountry,
			DateOfBirthContact=@DateOfBirthContact Where ContactID=@ContactID
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 3	-- 3 : Unknow error
		END CATCH
			select 0	-- 0 : All right
End


GO
/****** Object:  StoredProcedure [dbo].[UpdateSegment]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[UpdateSegment]
(
@SegmentID int,
@SegmentName nvarchar(250)
)
as
Begin
IF (Exists (select * from Segment Where Segment.SegmentName=@SegmentName and Segment.SegmentID!=@SegmentID))
			begin
				Select 2  -- 2 : Name Already in table
			end


		BEGIN TRAN
		BEGIN TRY
			UPDATE Segment Set SegmentName=@SegmentName
			Where SegmentID=@SegmentID
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 1	-- 1 : Unknow error
			return
		END CATCH
			select 0	-- 0 : All right
End
GO
/****** Object:  StoredProcedure [dbo].[UpdateUser]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[UpdateUser]
(
	@UserId						int,
   @UserFName                 NVARCHAR(500)         ,
   @UserLName              NVARCHAR(500)        ,
   @UserLogin              NVARCHAR(200)         ,
   @UserPassword              Nvarchar(50) 		,
   @Admin       bit               ,
   @Active                bit	
)
as
Begin
		BEGIN TRAN
		BEGIN TRY
			UPDATE [User] Set UserFName=@UserFName, UserLName= @UserLName, UserLogin=@UserLogin, UserPassword=HASHBYTES('SHA2_512', @UserPassword), [Admin]=@Admin, Active=@Active
			Where UserId=@UserId
			COMMIT TRAN
		END TRY
		BEGIN CATCH
			ROLLBACK TRAN
			select 1	-- 1 : Unknow error
		END CATCH
			select 0	-- 0 : All right
End


GO
/****** Object:  StoredProcedure [dbo].[UserLogin]    Script Date: 3/16/2017 1:54:45 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[UserLogin]
(
    @UserLogin NVARCHAR(200),
    @UserPassword  NVARCHAR(50)
)
AS
BEGIN

    SET NOCOUNT ON

    DECLARE @userID INT

    IF EXISTS (SELECT TOP 1 UserID FROM [dbo].[User] WHERE UserLogin=@UserLogin)
    BEGIN
        SET @userID=(SELECT UserID FROM [dbo].[User] WHERE UserLogin=@UserLogin AND UserPassword=HASHBYTES('SHA2_512', @UserPassword))

       IF(@userID IS NULL)
           Select -1--Incorrect password
       ELSE 
	   Begin
			if ((select [User].Active from [User] Where [User].UserId = @userID) in (1) and 
			(select [User].[Admin] from [User] Where [User].UserId = @userID) in (1))
			Select 1 -- active & admin so All right
			else if ((select [User].Active from [User] Where [User].UserId = @userID) in (1) and 
			(select [User].[Admin] from [User] Where [User].UserId = @userID) in (0))
			Select 2 -- active & not admin so No Problem
			else if ((select [User].Active from [User] Where [User].UserId = @userID) in (0) )
			select 0 -- not active
	   End           
    END
    ELSE
       Select -2--'Invalid login'
	

END
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Company"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 119
               Right = 211
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_Company'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_Company'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Contact"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 206
               Right = 231
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1155
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_Contact'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_Contact'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Segment"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 119
               Right = 209
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_Segment'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_Segment'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "User"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 208
            End
            DisplayFlags = 280
            TopColumn = 3
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 9
         Width = 284
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_User'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'V_User'
GO
USE [master]
GO
ALTER DATABASE [SMS+] SET  READ_WRITE 
GO
