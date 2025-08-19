Create database OnlineJewelleryDB;
use OnlineJewelleryDB;
-- Admin login table with role
CREATE TABLE AdminLoginMst (
	user_id INT PRIMARY KEY IDENTITY(1,1),
    userName VARCHAR(100) NOT NULL,
    Password VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL ,
	profileImage VARCHAR(255)
);


CREATE TABLE BrandMst (
    Brand_ID INT PRIMARY KEY IDENTITY(001,1), 
    Brand_Type VARCHAR(50) NOT NULL
);


CREATE TABLE CatMst (
    Cat_ID INT PRIMARY KEY IDENTITY(1001,1),
    Cat_Name VARCHAR(50) NOT NULL
);


CREATE TABLE CertifyMst (
    Certify_ID INT PRIMARY KEY IDENTITY(2001,1),
    Certify_Type VARCHAR(50) NOT NULL
);


CREATE TABLE ProdMst (
    Prod_ID INT PRIMARY KEY IDENTITY(1,1),
    Prod_Type VARCHAR(50) NOT NULL
);

CREATE TABLE ItemMst (
    Style_Code Int PRIMARY KEY Not Null Identity(1,1),  
    Pairs INT,                            
    Brand_ID INT,                         
    Cat_ID INT,                           
    Certify_ID INT,                       
    Prod_ID INT,                          
    Quantity DECIMAL(10,2),
	FOREIGN KEY (Brand_ID) REFERENCES BrandMst(Brand_ID),
	FOREIGN KEY (Cat_ID) REFERENCES CatMst(Cat_ID),
	FOREIGN KEY (Certify_ID) REFERENCES CertifyMst(Certify_ID),
	FOREIGN KEY (Prod_ID) REFERENCES ProdMst(Prod_ID)

);


CREATE TABLE DiamondMst (
    Dim_ID INT PRIMARY KEY IDENTITY(1,1),
    Style_Code Int,
    Dim_Name NVARCHAR(100),
	Dim_Description NVARCHAR(500),       
    Dim_Crt NVARCHAR(50),               
    Dim_Size NVARCHAR(50),              
    Dim_Amt DECIMAL(10,2),              
    DimQlty NVARCHAR(50),               
    DimType NVARCHAR(50),               
    DimSubType NVARCHAR(50),            
    Dim_Weight NVARCHAR(50),           
    DimImg NVARCHAR(255),

    FOREIGN KEY (Style_Code) REFERENCES ItemMst(Style_Code)
);

ALTER TABLE StoneMst
ALTER COLUMN Stone_Weight NVARCHAR(50);


CREATE TABLE GoldMst (
    Gold_ID INT PRIMARY KEY IDENTITY(1,1),
    Style_Code Int,
	Gold_Name NVARCHAR(100),         
    Gold_Description NVARCHAR(500),      
    Gold_Carat NVARCHAR(20),        
    Gold_Weight NVARCHAR(50),      
    Gold_Purity NVARCHAR(50),       
    Gold_Amt DECIMAL(10,2),         
    GoldImg NVARCHAR(255),

    FOREIGN KEY (Style_Code) REFERENCES ItemMst(Style_Code)
);

CREATE TABLE StoneMst (
    Stone_ID INT PRIMARY KEY IDENTITY(1,1),
    Style_Code Int,
    Stone_Name NVARCHAR(100), 
	Stone_Description NVARCHAR(500),      
    Stone_Quality NVARCHAR(50),       
    Stone_Weight NVARCHAR(50),       
    Stone_Size NVARCHAR(50),          
    Stone_Color NVARCHAR(50),         
    Stone_Amt DECIMAL(10,2),          
    Stone_Img NVARCHAR(255),

    FOREIGN KEY (Style_Code) REFERENCES ItemMst(Style_Code)
);

CREATE TABLE UserRegMst (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Fname NVARCHAR(50) NOT NULL,
    Lname NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    MobileNo NVARCHAR(15),
    Address NVARCHAR(255),
    City NVARCHAR(50),
    State NVARCHAR(50),
    ProfileImage NVARCHAR(255),
	Role NVARCHAR(50), 
    CreateDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE CartMst (
    CartID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL,
    Style_Code INT NOT NULL,
    ProductType NVARCHAR(50) NOT NULL, -- 'Diamond', 'Gold', or 'Stone'
    Quantity INT NOT NULL DEFAULT 1,
    DateAdded DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (UserID) REFERENCES UserRegMst(UserID),
    FOREIGN KEY (Style_Code) REFERENCES ItemMst(Style_Code)
);

CREATE TABLE OrderMst (
    Order_ID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT NOT NULL,
    Order_Date DATETIME DEFAULT GETDATE(),
    FullName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(255) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Total_Amount DECIMAL(18,2) NOT NULL,

    FOREIGN KEY (UserID) REFERENCES UserRegMst(UserID)
);


CREATE TABLE OrderDetailsMst (
    OrderDetail_ID INT PRIMARY KEY IDENTITY(1,1),
    Order_ID INT NOT NULL,
    Style_Code INT NOT NULL,
    ProductType NVARCHAR(50) NOT NULL,
    Quantity INT NOT NULL,
    Unit_Price DECIMAL(10,2) NOT NULL,
    Sub_Total DECIMAL(10,2) NOT NULL,

    FOREIGN KEY (Order_ID) REFERENCES OrderMst(Order_ID),
    FOREIGN KEY (Style_Code) REFERENCES ItemMst(Style_Code)
);





INSERT INTO ItemMst (Style_Code, Pairs, Brand_ID, Cat_ID, Certify_ID, Prod_ID, Quantity)
VALUES ('RNG001', 1, 2, 1, 3, 5, 1.00);
('RNG001', 1, 2, 1, 3, 5, 1.00);

Delete  from CatMst;

truncate table Inquiry;

select * from Inquiry;

ALTER TABLE ItemMst
DROP COLUMN Pairs;


CREATE TABLE Inquiry (
    InquiryID INT PRIMARY KEY IDENTITY(1,1),
    User_ID INT,
    Name NVARCHAR(100),
    Email NVARCHAR(100),
    Subject NVARCHAR(200),
    Message NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (User_ID) REFERENCES UserRegMst(UserID)
);
