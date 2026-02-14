CREATE TABLE UserRoles
(
    UserRoleId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    RoleId INT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);
