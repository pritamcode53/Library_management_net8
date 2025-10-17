-- Create Users table
CREATE TABLE IF NOT EXISTS Users (
    Id SERIAL PRIMARY KEY,
    Name TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL
);

-- Create Books table
CREATE TABLE IF NOT EXISTS Books (
    Id SERIAL PRIMARY KEY,
    Title TEXT NOT NULL,
    Author TEXT NOT NULL,
    PublishedYear INT,
    CoverImage BYTEA,
    AddedByUserId INT NOT NULL,
    FOREIGN KEY (AddedByUserId) REFERENCES Users(Id) ON DELETE CASCADE
);
