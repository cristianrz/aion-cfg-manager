using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

namespace AionCfgManager
{
    public enum LockState { Missing, Unlocked, Locked, Blocked }

    public interface ILocker
    {
        LockState StateOf(string path);
        void Lock(string path);
        void Unlock(string path);
    }

    /// <summary>
    /// The lock that was found to work with Origin's Aion: a deny entry for Administrators and for the current
    /// user covering write, append, extended attributes and delete.
    /// Two things must stay as they are, because the launcher falls back to default settings otherwise:
    ///  - changing normal attributes is NOT denied, since the launcher asks for that right when it reads the file;
    ///  - the read-only flag is NOT used, since the game clears it and overwrites the file.
    /// The rights are set through the API. "icacls /deny" with W also blocks reading.
    /// </summary>
    public class AclLocker : ILocker
    {
        const FileSystemRights Denied = FileSystemRights.WriteData | FileSystemRights.AppendData
            | FileSystemRights.WriteExtendedAttributes | FileSystemRights.Delete;
        const FileSystemRights NeededToRead = FileSystemRights.ReadData | FileSystemRights.ReadAttributes
            | FileSystemRights.ReadPermissions | FileSystemRights.Synchronize | FileSystemRights.WriteAttributes;

        static SecurityIdentifier[] Who()
        {
            using (WindowsIdentity me = WindowsIdentity.GetCurrent())
                return new[] { new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), me.User };
        }

        static AuthorizationRuleCollection Rules(FileSecurity s)
        {
            return s.GetAccessRules(true, false, typeof(SecurityIdentifier));
        }

        public LockState StateOf(string path)
        {
            if (!File.Exists(path)) return LockState.Missing;
            int locked = 0;
            SecurityIdentifier[] who = Who();
            foreach (FileSystemAccessRule r in Rules(File.GetAccessControl(path, AccessControlSections.Access)))
            {
                if (r.AccessControlType != AccessControlType.Deny) continue;
                if ((r.FileSystemRights & NeededToRead) != 0) return LockState.Blocked;
                if ((r.FileSystemRights & Denied) == Denied && Array.IndexOf(who, r.IdentityReference) >= 0) locked++;
            }
            return locked >= who.Length ? LockState.Locked : LockState.Unlocked;
        }

        static void RemoveDenies(FileSecurity s)
        {
            foreach (FileSystemAccessRule r in Rules(s))
                if (r.AccessControlType == AccessControlType.Deny) s.RemoveAccessRuleSpecific(r);
        }

        public void Unlock(string path)
        {
            FileSecurity s = File.GetAccessControl(path, AccessControlSections.Access);
            RemoveDenies(s);
            File.SetAccessControl(path, s);
            FileAttributes a = File.GetAttributes(path);
            if ((a & FileAttributes.ReadOnly) != 0) File.SetAttributes(path, a & ~FileAttributes.ReadOnly);
        }

        public void Lock(string path)
        {
            Unlock(path);
            FileSecurity s = File.GetAccessControl(path, AccessControlSections.Access);
            foreach (SecurityIdentifier id in Who())
                s.AddAccessRule(new FileSystemAccessRule(id, Denied, AccessControlType.Deny));
            File.SetAccessControl(path, s);
        }
    }
}
