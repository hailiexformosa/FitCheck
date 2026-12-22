SELECT
    OA.Id,
    OA.UserId,
    U.Username,
    U.Email,
    OA.Occasion,
    OA.CloudinaryPublicId,
    OA.DateCreated
FROM dbo.OutfitAnalysis AS OA
INNER JOIN dbo.[User] AS U
    ON OA.UserId = U.Id
ORDER BY OA.DateCreated DESC;