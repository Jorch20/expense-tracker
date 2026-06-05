DECLARE @UserId UNIQUEIDENTIFIER =
'11111111-1111-1111-1111-111111111111';

INSERT INTO Users
(
    Id,
    Email,
    PasswordHash,
    CreatedAt
)
VALUES
(
    @UserId,
    'demo@expensetracker.com',
    '$2a$11$ReplaceWithRealHash',
    GETUTCDATE()
);