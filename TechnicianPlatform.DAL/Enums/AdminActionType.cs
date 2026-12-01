namespace TechnicianPlatform.DAL.Enums
{
    // Decisions written to the Admin decisions log.
    public enum AdminActionType
    {
        ApproveTechnician,
        RejectTechnician,
        SuspendTechnician,
        ReactivateTechnician,
        DeactivateUser,
        ReactivateUser,
        ApproveEditRequest,
        RejectEditRequest,
        RespondComplaint,
        SaveCategory,
        RestoreAccount,
        ReviewCashPayment
    }
}
