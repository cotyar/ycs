// ------------------------------------------------------------------------------
//  <copyright company="Microsoft Corporation">
//      Copyright (c) Microsoft Corporation.  All rights reserved.
//  </copyright>
// ------------------------------------------------------------------------------

using System;

namespace Ycs
{
    /// <summary>
    /// Yjs parity: <c>createDocFromSnapshot(originDoc, snapshot, newDoc)</c> (src/utils/Snapshot.js).
    /// <br/>
    /// This is exposed as an extension method on <see cref="YDoc"/> - rather than as a member added to
    /// a partial <c>YDoc</c> class, the way this file's name suggests - because <c>YDoc</c> itself is
    /// not declared <c>partial</c> in <c>Utils/YDoc.cs</c>. The prep commit that made the other shared
    /// types partial for this wave (message "chore: make the shared types partial so parity work can
    /// land in separate files") made <see cref="YDocOptions"/> partial instead of <see cref="YDoc"/> in
    /// that file - almost certainly a copy/paste slip, since every other file in that commit correctly
    /// targeted the type this task's brief lists. <c>YDoc.cs</c> is not in this task's file-ownership
    /// list, so rather than edit it, <see cref="CreateDocFromSnapshot"/> is implemented as a static
    /// extension method that only touches <c>YDoc</c> members already <c>public</c>/<c>internal</c>
    /// (<see cref="YDoc.Gc"/>, <see cref="YDoc.ApplyUpdateV2(byte[], object, bool)"/>) plus the shared
    /// encode helper in <see cref="Snapshot"/>. Functionally this is a full substitute: callers use it
    /// exactly as they would a partial-class member (<c>originDoc.CreateDocFromSnapshot(snapshot)</c>).
    /// </summary>
    public static class YDocSnapshotExtensions
    {
        /// <example>
        ///   var doc = new YDoc(new YDocOptions { Gc = false });
        ///   doc.GetText().Insert(0, "world!");
        ///   var snapshot = doc.CreateSnapshot();
        ///   doc.GetText().Insert(0, "hello ");
        ///   var restored = doc.CreateDocFromSnapshot(snapshot);
        ///   // restored.GetText().ToString() == "world!"
        /// </example>
        public static YDoc CreateDocFromSnapshot(this YDoc originDoc, Snapshot snapshot, YDoc newDoc = null)
        {
            if (originDoc == null)
            {
                throw new ArgumentNullException(nameof(originDoc));
            }

            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            if (originDoc.Gc)
            {
                // we should not try to restore a GC-ed document, because some of the restored items might have their content deleted
                throw new Exception("Garbage-collection must be disabled in `originDoc`!");
            }

            var update = Snapshot.EncodeRestoreUpdateV2(originDoc, snapshot.DeleteSet, snapshot.StateVector);
            var target = newDoc ?? new YDoc();
            target.ApplyUpdateV2(update, transactionOrigin: "snapshot");
            return target;
        }
    }
}
