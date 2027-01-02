namespace TDM.Domain.Enums
{
    public static class StoreReceiptStatuses
    {
        public static bool IsValid(Guid id) => id == Active || id == Renamed || id == Forwarded
            || id == Transferred || id == Consolidated || id == Split || id == Revised;

        public static readonly Guid Active = Guid.Parse("c1e00000-0000-4000-8000-000000000001");
        public static readonly Guid Renamed = Guid.Parse("c1e00000-0000-4000-8000-000000000002");
        public static readonly Guid Forwarded = Guid.Parse("c1e00000-0000-4000-8000-000000000003");
        public static readonly Guid Transferred = Guid.Parse("c1e00000-0000-4000-8000-000000000004");
        public static readonly Guid Consolidated = Guid.Parse("c1e00000-0000-4000-8000-000000000005");
        public static readonly Guid Revised = Guid.Parse("c1e00000-0000-4000-8000-000000000007");

        public static readonly Guid Split = Guid.Parse("c1e00000-0000-4000-8000-000000000006");
    }
}
