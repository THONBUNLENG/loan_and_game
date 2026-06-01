-- ============================================================
-- GameHub Pro - Complete Database Setup Script
-- Run this in SSMS or Visual Studio SQL Server Object Explorer
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'GameHubProDB')
BEGIN
    ALTER DATABASE GameHubProDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GameHubProDB;
END
GO

CREATE DATABASE GameHubProDB;
GO

USE GameHubProDB;
GO

-- ============================================================
-- USERS TABLE
-- ============================================================
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    LastLogin DATETIME2 NULL,
    IsLocked BIT DEFAULT 0,
    FailedAttempts INT DEFAULT 0,
    Role NVARCHAR(20) DEFAULT 'User'
);
GO

-- ============================================================
-- QUIZ TABLES
-- ============================================================
CREATE TABLE Questions (
    QuestionID INT IDENTITY(1,1) PRIMARY KEY,
    QuestionText NVARCHAR(500) NOT NULL,
    OptionA NVARCHAR(200) NOT NULL,
    OptionB NVARCHAR(200) NOT NULL,
    OptionC NVARCHAR(200) NOT NULL,
    OptionD NVARCHAR(200) NOT NULL,
    CorrectAnswer CHAR(1) NOT NULL CHECK (CorrectAnswer IN ('A','B','C','D')),
    Category NVARCHAR(50) NOT NULL,
    Difficulty NVARCHAR(20) NOT NULL DEFAULT 'Medium'
);
GO

CREATE TABLE QuizScores (
    ScoreID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    Score INT NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    TotalQuestions INT NOT NULL DEFAULT 10,
    CorrectAnswers INT NOT NULL DEFAULT 0,
    DatePlayed DATETIME2 DEFAULT GETDATE()
);
GO

-- ============================================================
-- WORD SCRAMBLE TABLES
-- ============================================================
CREATE TABLE Words (
    WordID INT IDENTITY(1,1) PRIMARY KEY,
    Word NVARCHAR(50) NOT NULL,
    ScrambledWord NVARCHAR(50) NOT NULL,
    Hint NVARCHAR(200) NOT NULL,
    Difficulty NVARCHAR(20) NOT NULL,
    Category NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE WordScrambleScores (
    ScoreID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    Score INT NOT NULL,
    WordsSolved INT NOT NULL DEFAULT 0,
    Difficulty NVARCHAR(20) NOT NULL,
    DatePlayed DATETIME2 DEFAULT GETDATE()
);
GO

-- ============================================================
-- TYPING SPEED TABLES
-- ============================================================
CREATE TABLE TypingTexts (
    TextID INT IDENTITY(1,1) PRIMARY KEY,
    Content NVARCHAR(1000) NOT NULL,
    Difficulty NVARCHAR(20) NOT NULL DEFAULT 'Medium',
    WordCount INT NOT NULL
);
GO

CREATE TABLE TypingScores (
    ScoreID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    WPM DECIMAL(10,2) NOT NULL,
    Accuracy DECIMAL(5,2) NOT NULL,
    Duration INT NOT NULL,
    ErrorCount INT NOT NULL DEFAULT 0,
    DatePlayed DATETIME2 DEFAULT GETDATE()
);
GO

-- ============================================================
-- MEMORY MATRIX SCORES
-- ============================================================
CREATE TABLE MemoryScores (
    ScoreID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    Score INT NOT NULL,
    Difficulty NVARCHAR(20) NOT NULL,
    Moves INT NOT NULL,
    TimeTaken INT NOT NULL,
    DatePlayed DATETIME2 DEFAULT GETDATE()
);
GO

-- ============================================================
-- COLOR REACTION SCORES
-- ============================================================
CREATE TABLE ReactionScores (
    ScoreID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    AvgReactionMs INT NOT NULL,
    BestReactionMs INT NOT NULL,
    Score INT NOT NULL,
    Rounds INT NOT NULL DEFAULT 10,
    DatePlayed DATETIME2 DEFAULT GETDATE()
);
GO

-- ============================================================
-- LOAN MANAGEMENT TABLES
-- ============================================================
CREATE TABLE Borrowers (
    BorrowerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NOT NULL,
    Address NVARCHAR(300) NULL,
    NationalID NVARCHAR(50) NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);
GO

CREATE TABLE Loans (
    LoanID INT IDENTITY(1,1) PRIMARY KEY,
    BorrowerID INT NOT NULL FOREIGN KEY REFERENCES Borrowers(BorrowerID),
    LoanAmount DECIMAL(18,2) NOT NULL,
    InterestRate DECIMAL(5,2) NOT NULL,
    TermMonths INT NOT NULL,
    StartDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending','Approved','Active','Paid','Defaulted')),
    ApprovedBy NVARCHAR(50) NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);
GO

CREATE TABLE Payments (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    LoanID INT NOT NULL FOREIGN KEY REFERENCES Loans(LoanID),
    AmountPaid DECIMAL(18,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    RemainingBalance DECIMAL(18,2) NOT NULL,
    Notes NVARCHAR(300) NULL,
    RecordedAt DATETIME2 DEFAULT GETDATE()
);
GO

CREATE TABLE LoanAudit (
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    LoanID INT NOT NULL FOREIGN KEY REFERENCES Loans(LoanID),
    Action NVARCHAR(100) NOT NULL,
    ChangedBy NVARCHAR(50) NOT NULL,
    ChangedAt DATETIME2 DEFAULT GETDATE(),
    Details NVARCHAR(500) NULL
);
GO

-- ============================================================
-- INDEXES
-- ============================================================
CREATE INDEX IX_QuizScores_UserID ON QuizScores(UserID);
CREATE INDEX IX_TypingScores_UserID ON TypingScores(UserID);
CREATE INDEX IX_MemoryScores_UserID ON MemoryScores(UserID);
CREATE INDEX IX_ReactionScores_UserID ON ReactionScores(UserID);
CREATE INDEX IX_Loans_BorrowerID ON Loans(BorrowerID);
CREATE INDEX IX_Payments_LoanID ON Payments(LoanID);
GO

-- ============================================================
-- VIEWS
-- ============================================================
CREATE VIEW vw_Leaderboard AS
SELECT 'Quiz' AS GameType, u.Username, qs.Score, qs.DatePlayed
FROM QuizScores qs JOIN Users u ON qs.UserID = u.UserID
UNION ALL
SELECT 'Memory Matrix', u.Username, ms.Score, ms.DatePlayed
FROM MemoryScores ms JOIN Users u ON ms.UserID = u.UserID
UNION ALL
SELECT 'Word Scramble', u.Username, ws.Score, ws.DatePlayed
FROM WordScrambleScores ws JOIN Users u ON ws.UserID = u.UserID
UNION ALL
SELECT 'Typing Speed', u.Username, CAST(ts.WPM AS INT), ts.DatePlayed
FROM TypingScores ts JOIN Users u ON ts.UserID = u.UserID
UNION ALL
SELECT 'Color Reaction', u.Username, rs.Score, rs.DatePlayed
FROM ReactionScores rs JOIN Users u ON rs.UserID = u.UserID;
GO

CREATE VIEW vw_LoanSummary AS
SELECT 
    l.LoanID,
    b.FullName AS BorrowerName,
    b.Phone,
    l.LoanAmount,
    l.InterestRate,
    l.TermMonths,
    l.StartDate,
    l.Status,
    ISNULL((SELECT SUM(AmountPaid) FROM Payments WHERE LoanID = l.LoanID), 0) AS TotalPaid,
    l.LoanAmount - ISNULL((SELECT SUM(AmountPaid) FROM Payments WHERE LoanID = l.LoanID), 0) AS OutstandingBalance
FROM Loans l
JOIN Borrowers b ON l.BorrowerID = b.BorrowerID;
GO

-- ============================================================
-- STORED PROCEDURES
-- ============================================================
CREATE PROCEDURE sp_GetTopLeaderboard
    @GameType NVARCHAR(50) = NULL,
    @TopN INT = 20
AS
BEGIN
    SELECT TOP (@TopN) GameType, Username, Score, DatePlayed,
           RANK() OVER (PARTITION BY GameType ORDER BY Score DESC) AS Rank
    FROM vw_Leaderboard
    WHERE (@GameType IS NULL OR GameType = @GameType)
    ORDER BY GameType, Score DESC;
END
GO

CREATE PROCEDURE sp_GetUserStats
    @UserID INT
AS
BEGIN
    SELECT 
        (SELECT COUNT(*) FROM QuizScores WHERE UserID = @UserID) +
        (SELECT COUNT(*) FROM MemoryScores WHERE UserID = @UserID) +
        (SELECT COUNT(*) FROM WordScrambleScores WHERE UserID = @UserID) +
        (SELECT COUNT(*) FROM TypingScores WHERE UserID = @UserID) +
        (SELECT COUNT(*) FROM ReactionScores WHERE UserID = @UserID) AS TotalGamesPlayed,
        (SELECT ISNULL(MAX(Score),0) FROM QuizScores WHERE UserID = @UserID) AS BestQuizScore,
        (SELECT ISNULL(MAX(Score),0) FROM MemoryScores WHERE UserID = @UserID) AS BestMemoryScore,
        (SELECT ISNULL(MAX(WPM),0) FROM TypingScores WHERE UserID = @UserID) AS BestWPM,
        (SELECT COUNT(*) FROM Loans WHERE Status = 'Active') AS ActiveLoans;
END
GO

-- ============================================================
-- SEED DATA: ADMIN USER (Password: Admin@123)
-- SHA256 of "Admin@123" = 0a041b9462caa4a31bac3567e0b6e6fd9100787db2ab433d96f6d178cabfce90
-- ============================================================
INSERT INTO Users (Username, PasswordHash, Email, Role) VALUES
('admin', '0a041b9462caa4a31bac3567e0b6e6fd9100787db2ab433d96f6d178cabfce90', 'admin@gamehubpro.com', 'Admin'),
('demo', '2cf24dba5fb0a30e26e83b2ac5b9e29e1b161e5c1fa7425e73043362938b9824', 'demo@gamehubpro.com', 'User');
GO

-- ============================================================
-- SEED DATA: 50+ QUIZ QUESTIONS
-- ============================================================
INSERT INTO Questions (QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, Category, Difficulty) VALUES
-- Science
('What is the chemical symbol for Gold?', 'Go', 'Gd', 'Au', 'Ag', 'C', 'Science', 'Easy'),
('How many bones are in the adult human body?', '196', '206', '216', '226', 'B', 'Science', 'Medium'),
('What planet is known as the Red Planet?', 'Venus', 'Jupiter', 'Mars', 'Saturn', 'C', 'Science', 'Easy'),
('What is the speed of light (approx) in km/s?', '200,000', '300,000', '400,000', '150,000', 'B', 'Science', 'Medium'),
('What gas do plants absorb from the atmosphere?', 'Oxygen', 'Nitrogen', 'Carbon Dioxide', 'Hydrogen', 'C', 'Science', 'Easy'),
('What is the atomic number of Carbon?', '4', '6', '8', '12', 'B', 'Science', 'Medium'),
('What is the powerhouse of the cell?', 'Nucleus', 'Ribosome', 'Mitochondria', 'Golgi Body', 'C', 'Science', 'Easy'),
('What is the most abundant gas in Earth atmosphere?', 'Oxygen', 'Carbon Dioxide', 'Argon', 'Nitrogen', 'D', 'Science', 'Medium'),
('How many chromosomes does a human cell have?', '23', '44', '46', '48', 'C', 'Science', 'Medium'),
('What is the boiling point of water in Celsius?', '90', '95', '100', '105', 'C', 'Science', 'Easy'),
-- History
('In what year did World War II end?', '1943', '1944', '1945', '1946', 'C', 'History', 'Easy'),
('Who was the first President of the United States?', 'John Adams', 'Thomas Jefferson', 'Benjamin Franklin', 'George Washington', 'D', 'History', 'Easy'),
('The Berlin Wall fell in what year?', '1987', '1988', '1989', '1991', 'C', 'History', 'Medium'),
('Who painted the Mona Lisa?', 'Michelangelo', 'Raphael', 'Leonardo da Vinci', 'Donatello', 'C', 'History', 'Easy'),
('In which year did the Titanic sink?', '1910', '1912', '1914', '1916', 'B', 'History', 'Easy'),
('Who was the first human to walk on the moon?', 'Buzz Aldrin', 'Yuri Gagarin', 'Neil Armstrong', 'Alan Shepard', 'C', 'History', 'Easy'),
('The French Revolution began in what year?', '1776', '1789', '1799', '1815', 'B', 'History', 'Medium'),
('Which empire was ruled by Julius Caesar?', 'Greek', 'Ottoman', 'Roman', 'Byzantine', 'C', 'History', 'Easy'),
('The Great Wall of China was primarily built to defend against?', 'Mongols', 'Japanese', 'Koreans', 'Tibetans', 'A', 'History', 'Medium'),
('Who wrote the Declaration of Independence?', 'George Washington', 'John Adams', 'Thomas Jefferson', 'James Madison', 'C', 'History', 'Medium'),
-- Technology
('What does CPU stand for?', 'Central Power Unit', 'Central Processing Unit', 'Computer Processing Unit', 'Control Processing Unit', 'B', 'Technology', 'Easy'),
('Who founded Microsoft?', 'Steve Jobs', 'Bill Gates', 'Mark Zuckerberg', 'Larry Page', 'B', 'Technology', 'Easy'),
('What programming language is known as the mother of all languages?', 'FORTRAN', 'COBOL', 'C', 'Assembly', 'C', 'Technology', 'Hard'),
('What does HTML stand for?', 'Hyper Text Markup Language', 'High Tech Modern Language', 'Hyper Transfer Markup Language', 'Home Tool Markup Language', 'A', 'Technology', 'Easy'),
('Which company developed the Android OS?', 'Apple', 'Microsoft', 'Samsung', 'Google', 'D', 'Technology', 'Easy'),
('What does RAM stand for?', 'Read Access Memory', 'Random Access Memory', 'Rapid Access Memory', 'Real Access Memory', 'B', 'Technology', 'Easy'),
('The first computer bug was an actual?', 'Spider', 'Moth', 'Ant', 'Beetle', 'B', 'Technology', 'Hard'),
('What is the binary representation of 10?', '0010', '1000', '1010', '1100', 'C', 'Technology', 'Medium'),
('TCP/IP stands for?', 'Transmission Control Protocol/Internet Protocol', 'Transfer Control Protocol/IP', 'Technical Communication Protocol/Internet Packet', 'Transmission Computer Protocol/Internet Protocol', 'A', 'Technology', 'Medium'),
('Which language is used for styling web pages?', 'HTML', 'JavaScript', 'CSS', 'Python', 'C', 'Technology', 'Easy'),
-- Geography
('What is the capital of Australia?', 'Sydney', 'Melbourne', 'Canberra', 'Brisbane', 'C', 'Geography', 'Medium'),
('Which is the longest river in the world?', 'Amazon', 'Nile', 'Mississippi', 'Yangtze', 'B', 'Geography', 'Easy'),
('What is the smallest country in the world?', 'Monaco', 'San Marino', 'Vatican City', 'Liechtenstein', 'C', 'Geography', 'Easy'),
('Which continent has the most countries?', 'Asia', 'Europe', 'Africa', 'South America', 'C', 'Geography', 'Medium'),
('Mount Everest is located on the border of?', 'India and China', 'Nepal and China', 'Nepal and India', 'Tibet and India', 'B', 'Geography', 'Medium'),
('What is the capital of Japan?', 'Osaka', 'Kyoto', 'Tokyo', 'Hiroshima', 'C', 'Geography', 'Easy'),
('The Amazon rainforest is primarily in which country?', 'Colombia', 'Peru', 'Brazil', 'Venezuela', 'C', 'Geography', 'Easy'),
('Which ocean is the largest?', 'Atlantic', 'Indian', 'Arctic', 'Pacific', 'D', 'Geography', 'Easy'),
('What is the capital of Canada?', 'Toronto', 'Vancouver', 'Ottawa', 'Montreal', 'C', 'Geography', 'Medium'),
('The Sahara Desert is located on which continent?', 'Asia', 'Africa', 'Australia', 'South America', 'B', 'Geography', 'Easy'),
-- Sports
('How many players are in a soccer team on the field?', '9', '10', '11', '12', 'C', 'Sports', 'Easy'),
('Which country has won the most FIFA World Cups?', 'Germany', 'Italy', 'Argentina', 'Brazil', 'D', 'Sports', 'Easy'),
('How many rings are on the Olympic flag?', '4', '5', '6', '7', 'B', 'Sports', 'Easy'),
('What sport is played at Wimbledon?', 'Badminton', 'Squash', 'Tennis', 'Racquetball', 'C', 'Sports', 'Easy'),
('How many players are in a basketball team on court?', '4', '5', '6', '7', 'B', 'Sports', 'Easy'),
('The Tour de France is a famous race in which sport?', 'Running', 'Swimming', 'Cycling', 'Triathlon', 'C', 'Sports', 'Easy'),
('What is the maximum score in a single game of bowling?', '200', '250', '270', '300', 'D', 'Sports', 'Medium'),
('In chess, which piece can only move diagonally?', 'Rook', 'Knight', 'Bishop', 'Queen', 'C', 'Sports', 'Easy'),
('Which country invented basketball?', 'USA', 'Canada', 'UK', 'Spain', 'B', 'Sports', 'Hard'),
('How long is a standard marathon in kilometers?', '40', '41', '42.195', '43', 'C', 'Sports', 'Medium');
GO

-- ============================================================
-- SEED DATA: 100 WORDS FOR WORD SCRAMBLE
-- ============================================================
INSERT INTO Words (Word, ScrambledWord, Hint, Difficulty, Category) VALUES
-- Easy (4-5 letters)
('APPLE', 'PPALE', 'A common red or green fruit', 'Easy', 'Food'),
('BRAIN', 'BNAIR', 'The organ for thinking', 'Easy', 'Body'),
('CLOUD', 'DOLCU', 'Found in the sky', 'Easy', 'Nature'),
('DREAM', 'MARED', 'What you see when sleeping', 'Easy', 'Mind'),
('EARTH', 'TAHER', 'Our planet', 'Easy', 'Nature'),
('FLAME', 'LMAFE', 'Fire produces this', 'Easy', 'Science'),
('GRACE', 'RGAEC', 'Elegance of movement', 'Easy', 'Abstract'),
('HEART', 'THAER', 'The organ that pumps blood', 'Easy', 'Body'),
('IMAGE', 'MIAEG', 'A visual representation', 'Easy', 'Art'),
('JUDGE', 'JDGUE', 'A person who makes legal decisions', 'Easy', 'Law'),
('KNIFE', 'KNFIE', 'A cutting tool', 'Easy', 'Kitchen'),
('LIGHT', 'THGIL', 'Opposite of darkness', 'Easy', 'Science'),
('MOUSE', 'OMUES', 'Small rodent or computer device', 'Easy', 'Tech'),
('NIGHT', 'GITHN', 'Time when stars appear', 'Easy', 'Nature'),
('OCEAN', 'NAECO', 'A vast body of salt water', 'Easy', 'Nature'),
('PIANO', 'PAINО', 'A musical instrument with keys', 'Easy', 'Music'),
('QUEEN', 'EEUQN', 'Female ruler of a kingdom', 'Easy', 'Royalty'),
('RIVER', 'RVIRE', 'A flowing body of water', 'Easy', 'Nature'),
('STORM', 'TSOMR', 'Severe weather with rain and wind', 'Easy', 'Weather'),
('TIGER', 'ITREG', 'Large striped wild cat', 'Easy', 'Animals'),
('UMBRA', 'BRMAU', 'The darkest part of a shadow', 'Easy', 'Science'),
('VITAL', 'LAVIT', 'Essential or necessary', 'Easy', 'Abstract'),
('WATER', 'WATRE', 'Clear liquid essential for life', 'Easy', 'Nature'),
('XENON', 'NOEXN', 'A noble gas element', 'Easy', 'Science'),
('YIELD', 'YILDE', 'To give way or produce', 'Easy', 'Abstract'),
('ZONES', 'ZONSE', 'Divided areas or regions', 'Easy', 'Geography'),
-- Medium (6-7 letters)
('BRIDGE', 'GBDRIE', 'Structure to cross a gap', 'Medium', 'Architecture'),
('CASTLE', 'LACTSE', 'A large fortified building', 'Medium', 'Architecture'),
('DANCER', 'NACDER', 'A person who performs dance', 'Medium', 'Art'),
('ENGINE', 'NEGNIE', 'A machine that produces power', 'Medium', 'Tech'),
('FOREST', 'TSRFEO', 'A large area with trees', 'Medium', 'Nature'),
('GUITAR', 'GUITRA', 'A stringed musical instrument', 'Medium', 'Music'),
('HARBOR', 'HRABOR', 'A safe place for ships', 'Medium', 'Geography'),
('ISLAND', 'DNAILS', 'Land surrounded by water', 'Medium', 'Geography'),
('JUNGLE', 'LUNEJG', 'A dense tropical forest', 'Medium', 'Nature'),
('KNIGHT', 'TNHGIK', 'A medieval warrior on horseback', 'Medium', 'History'),
('LOCKET', 'TKLCOE', 'A small ornamental case', 'Medium', 'Jewelry'),
('MARBLE', 'BLAMER', 'A type of stone used in sculptures', 'Medium', 'Materials'),
('NAPKIN', 'NPANIK', 'A cloth used at meals', 'Medium', 'Kitchen'),
('ORANGE', 'GNERAO', 'A citrus fruit with same-named color', 'Medium', 'Food'),
('PARROT', 'RATPRO', 'A colorful talking bird', 'Medium', 'Animals'),
('QUARTZ', 'TRAZUQ', 'A common mineral in rocks', 'Medium', 'Science'),
('RAISIN', 'NIASLR', 'A dried grape', 'Medium', 'Food'),
('SADDLE', 'DASSEL', 'A seat on a horse', 'Medium', 'Animals'),
('TABLET', 'BLATLET', 'A portable computing device', 'Medium', 'Tech'),
('UNIQUE', 'QINEUU', 'One of a kind', 'Medium', 'Abstract'),
('VALLEY', 'LAVLEY', 'A low area between hills', 'Medium', 'Geography'),
('WALNUT', 'TAUNLW', 'A type of tree nut', 'Medium', 'Food'),
('YELLOW', 'LOYWLE', 'The color of the sun', 'Medium', 'Colors'),
('ZIPPER', 'PERPIZ', 'A fastening device on clothes', 'Medium', 'Clothing'),
('CANDLE', 'ELNDAC', 'A wax cylinder that produces light', 'Medium', 'Home'),
('DOLLAR', 'LOLARD', 'A unit of American currency', 'Medium', 'Finance'),
('FABRIC', 'BIRFCA', 'Woven or knitted material', 'Medium', 'Materials'),
('GOBLIN', 'NILBOG', 'A mischievous mythical creature', 'Medium', 'Fantasy'),
('HELMET', 'LETHME', 'Protective head gear', 'Medium', 'Safety'),
('INSECT', 'SCTNEI', 'A small six-legged creature', 'Medium', 'Biology'),
-- Hard (8-10 letters)
('AIRPLANE', 'ALEINAPR', 'A vehicle that flies', 'Hard', 'Transport'),
('BASEBALL', 'LALEBSBA', 'A popular American sport', 'Hard', 'Sports'),
('CALENDAR', 'RAEDCANL', 'A chart showing days and months', 'Hard', 'Time'),
('DAUGHTER', 'TADHUREG', 'A female offspring', 'Hard', 'Family'),
('ELEPHANT', 'PHAETENL', 'The largest land animal', 'Hard', 'Animals'),
('FOOTBALL', 'LALBTOOF', 'A popular field sport with a ball', 'Hard', 'Sports'),
('GRATEFUL', 'ELFTUGRA', 'Feeling thankful', 'Hard', 'Abstract'),
('HOSPITAL', 'POLHTAIS', 'A place for medical treatment', 'Hard', 'Buildings'),
('INTERNET', 'ENNRTEIT', 'A global network of computers', 'Hard', 'Tech'),
('JEALOUSY', 'OSULEJAY', 'Feeling of envy', 'Hard', 'Emotions'),
('KEYBOARD', 'DYRAOEKB', 'Input device for computers', 'Hard', 'Tech'),
('LANGUAGE', 'GNAEULAG', 'A system of communication', 'Hard', 'Abstract'),
('MEDICINE', 'INDIEMCE', 'A substance used to treat illness', 'Hard', 'Health'),
('NOVEMBER', 'RVBOEMEN', 'The eleventh month of the year', 'Hard', 'Time'),
('OPPOSITE', 'OOPSITEP', 'Something completely different', 'Hard', 'Abstract'),
('PARADISE', 'IRDASEPA', 'A perfect place or heaven', 'Hard', 'Abstract'),
('QUESTION', 'NSOIQUET', 'An inquiry or query', 'Hard', 'Abstract'),
('RESEARCH', 'CRASHERE', 'A careful study of a subject', 'Hard', 'Academic'),
('SCHEDULE', 'UHDCELSE', 'A plan for a series of events', 'Hard', 'Time'),
('TREASURE', 'REATESUR', 'Hidden valuable things', 'Hard', 'Adventure'),
('UMBRELLA', 'LALBMRUE', 'Used for protection from rain', 'Hard', 'Weather'),
('VARIABLE', 'LBEAIVAR', 'Something that can change', 'Hard', 'Math'),
('WARRANTY', 'RYTNAWRA', 'A guarantee of quality', 'Hard', 'Finance'),
('XYLOPHONE', 'PYHLOENOX', 'A percussion instrument with bars', 'Hard', 'Music'),
('YESTERDAY', 'TAYSERYED', 'The day before today', 'Hard', 'Time'),
('ZOOLOGIST', 'ZOOITGOLS', 'A scientist who studies animals', 'Hard', 'Science'),
('ADVENTURE', 'DREVEUANT', 'An exciting journey or experience', 'Hard', 'Abstract'),
('BEAUTIFUL', 'LABUETIFU', 'Pleasing to the senses', 'Hard', 'Abstract'),
('CELEBRATE', 'REECBLATE', 'To acknowledge an occasion', 'Hard', 'Abstract'),
('DIMENSION', 'IDNOSMINE', 'A measure of size or extent', 'Hard', 'Math');
GO

-- ============================================================
-- SEED DATA: TYPING TEXTS
-- ============================================================
INSERT INTO TypingTexts (Content, Difficulty, WordCount) VALUES
('The quick brown fox jumps over the lazy dog. This sentence contains every letter of the alphabet and is commonly used for typing practice.', 'Easy', 26),
('Programming is the art of telling another human what one wants the computer to do. Good code is its own best documentation.', 'Easy', 24),
('The sun sets slowly over the distant mountains, painting the sky in shades of orange and pink. A gentle breeze rustles the leaves.', 'Easy', 26),
('To be or not to be, that is the question. Whether it is nobler in the mind to suffer the slings and arrows of outrageous fortune.', 'Easy', 29),
('In a hole in the ground there lived a hobbit. Not a nasty, dirty, wet hole, filled with the ends of worms and an oozy smell.', 'Easy', 27),
('The best way to predict the future is to create it. Success is not final, failure is not fatal; it is the courage to continue that counts.', 'Medium', 28),
('Computer science is no more about computers than astronomy is about telescopes. The fundamental question of computer science is what can be automated.', 'Medium', 23),
('Science is not only a disciple of reason but also one of romance and passion. The universe is not required to be in perfect harmony with human ambition.', 'Medium', 30),
('Knowledge is power. Information is liberating. Education is the premise of progress, in every society, in every family. Invest in yourself.', 'Medium', 22),
('The internet is becoming the town square for the global village of tomorrow. Technology is best when it brings people together and empowers them.', 'Medium', 25),
('Artificial intelligence is the new electricity. Just as electricity transformed many industries, AI will now change everything from healthcare to transportation.', 'Hard', 23),
('The complexity of software is an essential property, not an accidental one. Hence descriptions of a software entity that abstract away its complexity often abstract away its essence.', 'Hard', 29),
('Mathematics is the language in which God has written the universe. Without mathematics, there is no art, no science, no culture.', 'Hard', 22),
('The greatest glory in living lies not in never falling, but in rising every time we fall. Our greatest weakness lies in giving up too soon.', 'Hard', 28),
('In the digital age, privacy must be a priority. Is it possible to have security without privacy? I think not. Security and privacy go hand in hand.', 'Hard', 30),
('Data is the new oil of the digital economy. Like oil, data is valuable, but if unrefined it cannot really be used. It has to be changed into gas, plastic, chemicals.', 'Hard', 33),
('The measure of intelligence is the ability to change. The true sign of intelligence is not knowledge but imagination and creativity in solving problems.', 'Hard', 25),
('Every great developer you know got there by solving problems they were unqualified to solve until they actually did it. So just start building things.', 'Hard', 27),
('Software is eating the world. Every major company is becoming a software company, and most industries that seem to not be technology related are being transformed by software.', 'Hard', 29),
('The secret of getting ahead is getting started. The secret of getting started is breaking your complex overwhelming tasks into small manageable tasks, and then starting on the first one.', 'Hard', 32);
GO

-- ============================================================
-- SAMPLE BORROWERS AND LOANS
-- ============================================================
INSERT INTO Borrowers (FullName, Email, Phone, Address, NationalID) VALUES
('John Smith', 'john.smith@email.com', '555-0101', '123 Main Street, Springfield', 'NID001234'),
('Sarah Johnson', 'sarah.j@email.com', '555-0102', '456 Oak Avenue, Riverside', 'NID001235'),
('Michael Brown', 'mbrown@email.com', '555-0103', '789 Pine Road, Lakewood', 'NID001236');
GO

INSERT INTO Loans (BorrowerID, LoanAmount, InterestRate, TermMonths, StartDate, Status, ApprovedBy) VALUES
(1, 10000.00, 5.5, 24, '2024-01-15', 'Active', 'admin'),
(2, 5000.00, 4.0, 12, '2024-02-01', 'Active', 'admin'),
(3, 25000.00, 6.5, 60, '2024-03-10', 'Pending', NULL);
GO

PRINT 'GameHubProDB setup complete!';
PRINT 'Admin login: admin / Admin@123';
PRINT 'Demo login: demo / hello';
GO
