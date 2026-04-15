print '' print '*** using communityDb ***'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for PerishableLocationType
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableLocationType Table ***'
GO
INSERT INTO [dbo].[PerishableLocationType]
	([PerishableLocationTypeID],[Description])
VALUES
	('WALK-IN-FREEZER', 'Main industrial freezer unit'),
	('REFRIG-SHELF', 'Standard refrigerated shelving area'),
	('COLD-VAULT', 'High-security climate controlled vault'),
	('DEEP-CHILL', 'Blast chiller zone'),
	('DRY-STORAGE', 'Standard storage area for dry goods')
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for PerishableLocation
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableLocation Table ***'
GO
INSERT INTO [dbo].[PerishableLocation]
	([PerishableLocationTypeID],[IsFull],[MaxWeight],[StorageSize],[Active])
VALUES
	('WALK-IN-FREEZER', 0, 3220, 410, 1),
    ('REFRIG-SHELF',    0, 1030, 230, 0),
    ('DRY-STORAGE',     1, 1200, 140, 1)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for ItemLocationType
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the ItemLocationType Table ***'
GO
INSERT INTO [dbo].[ItemLocationType]
	([ItemLocationTypeID],[Description])
VALUES
	('Storage Rack',''),
	('Pallet',''),
	('Bulk','')
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-26
Summary:			Sample data for ItemLocation
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-26
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the ItemLocation Table ***'
GO
INSERT INTO [dbo].[ItemLocation]
	([ItemLocationTypeID],[IsFull],[MaxWeight],[StorageSize],[Active])
VALUES
	('Pallet',1,10,10,1),
	('Pallet',0,521,58,1),
	('Bulk',0,7483,243,0),
	('Storage Rack',0,320,42,1),
	('Storage Rack',0,2340,122,1)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Sample data for ItemType
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-008
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the ItemType Table ***'
GO
INSERT INTO [dbo].[ItemType]
	([ItemTypeID],[Description])
VALUES
	('Laptop',''),
	('Speaker',''),
	('Cup','')
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-08
Summary:			Sample data for Item
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-08
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the Item Table ***'
GO
INSERT INTO [dbo].[Item]
	([ItemID],[ItemLocationID],[Weight],[Fragile],[ItemTypeID],
	[AvgValue],[QtyOnHand],[QtyReserved])
VALUES
	('Dell Laptop',10000,6.7,0,'Laptop',8,1,5),
	('HP Laptop',null,6.5,0,'Laptop',10,3,1),
	('Mug',null,1.3,1,'Cup',8,23,4),
	('Glass Cup',10001,1,1,'Cup',8,45,2),
	('Plastic Cup',10002,1.7,0,'Cup',4,20,0),
	('Bose Speaker',10003,21.3,0,'Speaker',800,2,0)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Sample data for PerishableItemType
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableItemType Table ***'
GO
INSERT INTO [dbo].[PerishableItemType]
	([PerishableItemTypeID],[CorrectTemperature])
VALUES
	('Orange',41),
	('Apple',41),
	('Chicken Wings',37)
GO	

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Sample data for PerishableBatch
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the PerishableItemType Table ***'
GO
INSERT INTO [dbo].[PerishableBatch]
	([PerishableItemTypeID],[PerishableLocationID],[ItemCount],
	[ExpirationDate],[Weight],[Fragile],[Active])
VALUES
	('Orange',10000,43,'2026-03-03',4.2,0,1),
	('Apple',10001,3,'2025-12-12',7.1,0,0),
	('Chicken Wings',10002,12,'2026-01-01',1.2,1,1)
GO		

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Sample data for TempLog
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** adding to the TempLog Table ***'
GO
INSERT INTO [dbo].[TempLog]
	([PerishableLocationID],[UserID],[LoggedTime],
	[Temperature],[CorrectTemperature])
VALUES
	(10000,'11111111-1111-1111-1111-111111111111','2026-01-29',40,41),
	(10000,'11111111-1111-1111-1111-111111111111','2026-02-03',38,41),
	(10000,'11111111-1111-1111-1111-111111111111','2026-02-09',45,41),
	(10001,'11111111-1111-1111-1111-111111111111','2026-01-30',37,41),
	(10001,'11111111-1111-1111-1111-111111111111','2026-01-31',39,41),
	(10002,'11111111-1111-1111-1111-111111111111','2026-02-01',60,37)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-16
Summary:			Sample data for AppointmentService
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-16
What Was ChangedL	Initial Creation
</Summary>
*/
PRINT '' PRINT '*** adding to the AppointmentService Table ***'
GO

INSERT INTO [dbo].[AppointmentService]
(
[ProviderID],[ServiceName],[ServiceDescription],[SlotDate],[SlotTime],
[DurationMinutes],[ServiceType],[Capacity],[BookedCount],[Status],
[StreetAddress],[City],[State],[ZipCode],[Phone],[Email],[Website],
[ServiceSpecialties],[Requirements],[BeforeInstructions],[DuringInstructions],[AfterInstructions],
[OnlineBooking],[PhoneCheckIn],[OnlineQueueSystem],[AdvanceNotice],[SpecialRequirements],
[DeactivationReason],[DeactivationNotes],[DeactivationTiming],[ModificationReason],[DeactivatedAt]
)
VALUES

(
'98989898-9898-9898-9898-989898989898',
'Housing Law Consultation',
'Free legal advice and consultation for individuals and families facing housing issues including eviction, landlord disputes, and housing discrimination.',
'2026-03-10',
'14:00',
60,
'Law',
5,
2,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Housing Law,Landlord-tenant disputes,Eviction defense,Housing discrimination',
'Must be a resident of Linn County,Valid photo ID required,Bring relevant documents,Income must meet assistance guidelines',
'Gather lease agreements and written notices,Bring eviction or court paperwork,Arrive 15 minutes early',
'Meet with attorney to review situation,Discuss legal options and next steps,Receive guidance on documentation',
'Receive written summary of consultation,Follow-up available if needed,Confidentiality maintained',
1,1,0,
'24-48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'98989898-9898-9898-9898-989898989898',
'Family Law Consultation',
'Consultation services for divorce, custody, domestic violence, and child support matters.',
'2026-03-12',
'10:00',
60,
'Law',
4,
1,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Family Law,Divorce & custody,Domestic violence,Child support',
'Resident of Linn County,Valid photo ID required,Bring court documents if applicable',
'Bring marriage certificates and custody paperwork,Prepare list of questions,Arrive 10 minutes early',
'Discuss family situation and legal rights,Review custody or support options,Develop action plan',
'Receive next step instructions,Assistance with paperwork referrals,Confidential case review',
1,0,0,
'24-48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'98989898-9898-9898-9898-989898989898',
'Benefits & Assistance Help Session',
'Guidance with SNAP, Medicaid, disability benefits, and Social Security applications.',
'2026-03-15',
'13:30',
45,
'Law',
6,
3,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Benefits & Assistance,Social Security,SNAP/Medicaid,Disability benefits',
'Proof of income required,Bring denial letters if applicable,Must reside in service area',
'Bring benefit letters and income documentation,Have Social Security number available',
'Review eligibility for programs,Assist with applications,Explain appeal options',
'Application follow-up instructions provided,Referral to additional resources,Confidential assistance',
0,1,1,
'48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'98989898-9898-9898-9898-989898989898',
'Consumer Protection Consultation',
'Legal assistance for debt collection issues, bankruptcy alternatives, and consumer fraud cases.',
'2026-03-18',
'11:00',
60,
'Law',
3,
3,
'Full',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Consumer Protection,Debt collection,Bankruptcy alternatives,Consumer fraud',
'Bring copies of bills and collection notices,Valid photo ID required',
'Gather collection letters and credit reports,Prepare financial summary',
'Review debt situation,Discuss bankruptcy alternatives,Explore settlement options',
'Receive action plan and resource list,Follow-up scheduling available,All information confidential',
1,1,0,
'72 hours preferred',
'Interpreter services available upon request',
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Chronic Care Management Visit',
'Medical appointment focused on managing long-term conditions such as diabetes and hypertension.',
'2026-04-05',
'09:30',
30,
'Medical',
8,
3,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Chronic Care,Diabetes management,Blood pressure monitoring,Medication review',
'Valid ID required,Insurance card if applicable,Bring medication list',
'Monitor blood sugar before visit,Bring recent lab results',
'Review vitals and lab results,Adjust medications if needed,Discuss lifestyle recommendations',
'Follow-up appointment scheduled,Prescription updates sent to pharmacy,Lab work ordered if necessary',
1,1,0,
'24 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Emergency Dental Consultation',
'Immediate consultation for tooth pain, broken teeth, or urgent dental concerns.',
'2026-04-06',
'11:00',
30,
'Dental',
5,
4,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0607',
'contact@westsidedental.org',
'https://www.westsidedental.org',
'Emergency Dental,Tooth pain relief,Broken tooth repair,Infection treatment',
'Valid ID required,Insurance info if available',
'Avoid eating before visit if in severe pain,Arrive 10 minutes early',
'Assess dental emergency,Take X-rays if necessary,Provide treatment options',
'Prescriptions provided if needed,Follow-up scheduled,Post-treatment care instructions given',
1,1,0,
'24-48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'56565656-5656-5656-5656-565656565656',
'Small Claims Legal Advice',
'Legal guidance for filing or defending a small claims case.',
'2026-04-08',
'14:00',
60,
'Law',
6,
2,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Civil Law,Small claims filing,Court preparation,Legal documentation review',
'Bring court paperwork,Valid photo ID required',
'Prepare timeline of events,Bring copies of evidence',
'Review case details,Discuss filing procedures,Explain courtroom expectations',
'Provide next steps checklist,Referral for extended representation if needed,Confidential consultation',
1,1,0,
'48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'98989898-9898-9898-9898-989898989898',
'Substance Abuse Counseling Session',
'Confidential counseling for individuals seeking support with substance use recovery.',
'2026-04-10',
'16:00',
60,
'Mental Health',
6,
1,
'Available',
'650 Career Ln, Cedar Rapids, Iowa, 52405',
'Cedar Rapids',
'Iowa',
'52405',
'(319) 555-0606',
'info@eastsideclinic.org',
'https://www.eastsideclinic.org',
'Addiction Support,Substance recovery,Coping strategies,Relapse prevention',
'Intake assessment required,Consent forms signed',
'Complete intake questionnaire,Arrive 10 minutes early',
'Discuss recovery goals,Identify triggers,Develop coping plan',
'Provide community resource referrals,Schedule follow-up sessions,Confidential care maintained',
1,1,0,
'24-48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'98989898-9898-9898-9898-989898989898',
'Workforce Reentry Appointment',
'Support for individuals reentering the workforce after unemployment or incarceration.',
'2026-04-12',
'13:30',
45,
'Employment',
10,
7,
'Available',
'650 Career Ln, Cedar Rapids, Iowa, 52405',
'Cedar Rapids',
'Iowa',
'52405',
'(319) 555-0606',
'info@eastsideclinic.org',
'https://www.eastsideclinic.org',
'Employment Services,Resume assistance,Interview coaching,Job placement support',
'Valid ID required,Must be seeking employment',
'Bring resume if available,Prepare employment history details',
'Assess employment goals,Update resume,Practice interview questions',
'Receive job leads,Follow-up coaching offered,Referral to training programs if needed',
1,1,0,
'24-48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Comprehensive Housing Law Consultation',
'This extended consultation is designed for individuals and families experiencing complex housing issues such as eviction proceedings, unsafe living conditions, landlord retaliation, housing discrimination, or lease disputes. During this session, a licensed attorney will review your lease agreement, notices received, and any prior court filings. The goal is to assess your legal rights, explore potential defenses, and determine whether emergency legal action may be necessary. Clients will leave with a clear understanding of their options and a structured plan for next steps.',
'2026-04-15',
'10:00',
60,
'Law',
5,
1,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0607',
'contact@westsidedental.org',
'https://www.westsidedental.org',
'Housing Law,Eviction defense,Lease disputes,Housing discrimination',
'Must reside in service area,Valid government ID required,Bring all housing-related documents',
'Organize lease agreements and notices,Bring any court paperwork,Arrive 15 minutes early',
'Attorney reviews documentation,Discuss legal rights and possible defenses,Develop action plan',
'Receive written summary of advice,Referral for representation if needed,Follow-up appointment optional',
1,1,0,
'24-48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Community Health Primary Care Visit',
'This primary care appointment focuses on preventive health services and management of ongoing medical conditions. Patients may discuss symptoms, chronic illnesses, medication adjustments, and preventative screenings. The provider will conduct a physical examination, review vital signs, and assess overall wellness. This service emphasizes early detection of medical issues, patient education, and coordinated care planning to promote long-term health outcomes.',
'2026-04-16',
'09:00',
30,
'Medical',
8,
3,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0607',
'contact@westsidedental.org',
'https://www.westsidedental.org',
'Primary Care,Preventive screenings,Chronic disease management,Wellness exams',
'Valid ID required,Insurance information if available,Complete intake forms',
'Bring list of medications,Bring prior lab results if applicable,Arrive 15 minutes early',
'Conduct physical exam,Review symptoms and health history,Create treatment plan',
'Provide prescription updates,Schedule follow-up if needed,Share lab results securely',
1,1,1,
'24-48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Community Health Primary Care Visit for the Elderly',
'This primary care appointment focuses on preventive health services and management of ongoing medical conditions. Patients may discuss symptoms, chronic illnesses, medication adjustments, and preventative screenings. The provider will conduct a physical examination, review vital signs, and assess overall wellness. This service emphasizes early detection of medical issues, patient education, and coordinated care planning to promote long-term health outcomes.',
'2026-04-16',
'09:00',
30,
'Medical',
8,
3,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Primary Care,Preventive screenings,Chronic disease management,Wellness exams',
'Valid ID required,Insurance information if available,Complete intake forms',
'Bring list of medications,Bring prior lab results if applicable,Arrive 15 minutes early',
'Conduct physical exam,Review symptoms and health history,Create treatment plan',
'Provide prescription updates,Schedule follow-up if needed,Share lab results securely',
1,1,0,
'48 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Community Health Secondary Care',
'This primary care appointment focuses on preventive health services and management of ongoing medical conditions. Patients may discuss symptoms, chronic illnesses, medication adjustments, and preventative screenings. The provider will conduct a physical examination, review vital signs, and assess overall wellness. This service emphasizes early detection of medical issues, patient education, and coordinated care planning to promote long-term health outcomes.',
'2026-04-16',
'09:00',
30,
'Medical',
8,
3,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Primary Care,Preventive screenings,Chronic disease management,Wellness exams',
'Valid ID required,Insurance information if available,Complete intake forms',
'Bring list of medications,Bring prior lab results if applicable,Arrive 15 minutes early',
'Conduct physical exam,Review symptoms and health history,Create treatment plan',
'Provide prescription updates,Schedule follow-up if needed,Share lab results securely',
1,1,0,
'24 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Individual Mental Health Counseling Session',
'This confidential counseling session provides support for individuals experiencing anxiety, depression, trauma, or significant life stressors. A licensed mental health professional will guide the discussion in a safe and supportive environment, helping clients explore emotional challenges and develop practical coping strategies. The session may include cognitive-behavioral techniques, goal-setting exercises, and referrals to additional community resources when appropriate.',
'2026-04-17',
'14:30',
60,
'Mental Health',
6,
2,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Mental Health Support,Anxiety counseling,Depression support,Stress management',
'Complete intake assessment,Consent forms required',
'Complete mental health questionnaire,Arrive 10 minutes early',
'Discuss concerns and goals,Identify coping strategies,Develop personalized support plan',
'Schedule follow-up sessions if desired,Provide crisis resources if needed,Maintain confidentiality',
1,1,0,
'12-24 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Employment Rights & Workplace Consultation',
'This appointment provides guidance to individuals facing workplace discrimination, wrongful termination, wage disputes, or hostile work environments. During the consultation, a professional advisor will review employment contracts, disciplinary notices, and relevant documentation. The session focuses on clarifying legal protections, outlining potential complaint procedures, and identifying whether mediation or legal escalation may be appropriate.',
'2026-04-18',
'13:00',
60,
'Employment',
5,
0,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Employment Law,Wrongful termination claims,Wage and hour violations,Retaliation protections,Workplace Discrimination,Race and gender discrimination,Disability accommodation rights,Harassment reporting process,Wage Disputes,Overtime calculation review,Minimum wage violations,Final paycheck disputes',
'Valid government-issued photo ID,Bring employment contract or offer letter,Recent pay stubs (last 3 months),Any written disciplinary notices,Termination or resignation documentation,Employee handbook if available,Performance reviews or warnings,Written communication with employer (emails/texts),Witness contact information if applicable,Timeline of key employment events',
'Prepare timeline of employment events,Bring pay stubs if relevant',
'Review documentation,Discuss legal protections,Outline complaint options',
'Provide next steps checklist,Referral to additional services if needed,Confidential consultation',
1,1,1,
'72 hours preferred',
NULL,
NULL,
NULL,
NULL,
NULL,
NULL
),

(
'62626262-6262-6262-6262-626262626262',
'Employment Rights',
'This appointment provides guidance to individuals facing workplace discrimination, wrongful termination, wage disputes, or hostile work environments. During the consultation, a professional advisor will review employment contracts, disciplinary notices, and relevant documentation. The session focuses on clarifying legal protections, outlining potential complaint procedures, and identifying whether mediation or legal escalation may be appropriate.',
'2026-04-18',
'13:00',
60,
'Employment',
5,
0,
'Available',
'789 Court Ave',
'Cedar Rapids',
'Iowa',
'52402',
'(319) 555-0202',
'john@legalcenter.org',
'https://www.legalcenter.org',
'Employment Law,Wrongful termination claims,Wage and hour violations,Retaliation protections,Workplace Discrimination,Race and gender discrimination,Disability accommodation rights,Harassment reporting process,Wage Disputes,Overtime calculation review,Minimum wage violations,Final paycheck disputes',
'Valid government-issued photo ID,Bring employment contract or offer letter,Recent pay stubs (last 3 months),Any written disciplinary notices,Termination or resignation documentation,Employee handbook if available,Performance reviews or warnings,Written communication with employer (emails/texts),Witness contact information if applicable,Timeline of key employment events',
'Prepare timeline of employment events,Bring pay stubs if relevant',
'Review documentation,Discuss legal protections,Outline complaint options',
'Provide next steps checklist,Referral to additional services if needed,Confidential consultation',
1,1,1,
'24-48 hours preferred',
'Special Notes',
NULL,
NULL,
NULL,
NULL,
NULL
)

GO

