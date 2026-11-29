import { useCallback, useEffect, useState } from 'react';
import { createUser, fetchActivity, fetchRoles, fetchUsers, updateUser } from '../api/admin';
import { ErrorAlert } from '../components/ErrorAlert';
import { Modal } from '../components/Modal';
import { Spinner } from '../components/Spinner';
import type { CreateUserRequest, RoleDto, UpdateUserRequest, UserActivityLog, UserListItem } from '../types/api';

const emptyForm: CreateUserRequest = { username: '', displayName: '', password: '', isActive: true, employeeId: null, roleIds: [] };

export function AdminUsersPage() {
  const [users, setUsers] = useState<UserListItem[]>([]);
  const [roles, setRoles] = useState<RoleDto[]>([]);
  const [logs, setLogs] = useState<UserActivityLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [modal, setModal] = useState<'create' | 'edit' | null>(null);
  const [editing, setEditing] = useState<UserListItem | null>(null);
  const [form, setForm] = useState<CreateUserRequest>(emptyForm);
  const [newPassword, setNewPassword] = useState('');
  const [saving, setSaving] = useState(false);

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [u, r, a] = await Promise.all([fetchUsers(), fetchRoles(), fetchActivity(20)]);
      setUsers(u); setRoles(r); setLogs(a);
    } catch (e) { setError(e instanceof Error ? e.message : 'Failed to load admin data.'); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { void load(); }, [load]);

  const openCreate = () => { setEditing(null); setForm(emptyForm); setNewPassword(''); setModal('create'); };
  const openEdit = (u: UserListItem) => {
    setEditing(u);
    setForm({ username: u.username, displayName: u.displayName, password: '', isActive: u.isActive, employeeId: u.employeeId, roleIds: roles.filter(r => u.roles.includes(r.name)).map(r => r.id) });
    setNewPassword(''); setModal('edit');
  };

  const submit = async (e: React.FormEvent) => {
    e.preventDefault(); setSaving(true); setError(null);
    try {
      if (modal === 'create') await createUser(form);
      else if (editing) {
        const req: UpdateUserRequest = { username: form.username, displayName: form.displayName, isActive: form.isActive, employeeId: form.employeeId, roleIds: form.roleIds, newPassword: newPassword || null };
        await updateUser(editing.id, req);
      }
      setModal(null); await load();
    } catch (err) { setError(err instanceof Error ? err.message : 'Save failed.'); }
    finally { setSaving(false); }
  };

  const toggleRole = (roleId: number) => setForm(f => ({ ...f, roleIds: f.roleIds.includes(roleId) ? f.roleIds.filter(id => id !== roleId) : [...f.roleIds, roleId] }));

  return (
    <div className="page">
      <div className="page-header">
        <div><h1 className="page-title">Admin Dashboard</h1><p className="page-subtitle">Manage users, roles, and activity</p></div>
        <button className="button button-primary" onClick={openCreate}>Create user</button>
      </div>
      {error ? <ErrorAlert message={error} /> : null}
      {loading ? <Spinner /> : (
        <>
          <section className="card card-padded">
            <h2>Users</h2>
            <div className="table-wrap">
              <table className="table">
                <thead><tr><th>Username</th><th>Display name</th><th>Roles</th><th>Employee</th><th>Active</th><th></th></tr></thead>
                <tbody>
                  {users.map(u => (
                    <tr key={u.id}>
                      <td>{u.username}</td><td>{u.displayName}</td><td>{u.roles.join(', ')}</td><td>{u.employeeId ?? '—'}</td><td>{u.isActive ? 'Yes' : 'No'}</td>
                      <td><button className="button button-ghost button-small" onClick={() => openEdit(u)}>Edit</button></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </section>

          <section className="card card-padded" style={{ marginTop: 16 }}>
            <h2>Roles & Permissions</h2>
            <div className="table-wrap">
              <table className="table">
                <thead><tr><th>Role</th><th>System</th><th>Permissions</th></tr></thead>
                <tbody>
                  {roles.map(r => <tr key={r.id}><td>{r.name}</td><td>{r.isSystem ? 'Yes' : 'No'}</td><td>{r.permissions.map(p => p.code).join(', ')}</td></tr>)}
                </tbody>
              </table>
            </div>
          </section>

          <section className="card card-padded" style={{ marginTop: 16 }}>
            <h2>Recent activity</h2>
            <div className="table-wrap">
              <table className="table">
                <thead><tr><th>Time (UTC)</th><th>User</th><th>Action</th><th>Entity</th><th>Details</th></tr></thead>
                <tbody>
                  {logs.map(l => <tr key={l.id}><td>{new Date(l.createdAtUtc).toLocaleString()}</td><td>{l.username}</td><td>{l.action}</td><td>{l.entityType} #{l.entityId}</td><td>{l.details}</td></tr>)}
                </tbody>
              </table>
            </div>
          </section>
        </>
      )}

      {modal ? (
        <Modal title={modal === 'create' ? 'Create user' : 'Edit user'} onClose={() => setModal(null)}>
          <form className="form" onSubmit={submit}>
            <label className="field"><span>Username</span><input className="input" value={form.username} onChange={e => setForm({ ...form, username: e.target.value })} required /></label>
            <label className="field"><span>Display name</span><input className="input" value={form.displayName} onChange={e => setForm({ ...form, displayName: e.target.value })} required /></label>
            {modal === 'create' ? (
              <label className="field"><span>Password</span><input className="input" type="password" value={form.password} onChange={e => setForm({ ...form, password: e.target.value })} required minLength={8} /></label>
            ) : (
              <label className="field"><span>New password (optional)</span><input className="input" type="password" value={newPassword} onChange={e => setNewPassword(e.target.value)} minLength={8} /></label>
            )}
            <label className="field"><span>Employee ID (optional)</span><input className="input" type="number" value={form.employeeId ?? ''} onChange={e => setForm({ ...form, employeeId: e.target.value ? Number(e.target.value) : null })} /></label>
            <label className="field checkbox-field"><input type="checkbox" checked={form.isActive} onChange={e => setForm({ ...form, isActive: e.target.checked })} /><span>Active</span></label>
            <fieldset className="field"><legend>Roles</legend>
              {roles.map(r => (
                <label key={r.id} className="checkbox-field" style={{ display: 'flex', gap: 8 }}>
                  <input type="checkbox" checked={form.roleIds.includes(r.id)} onChange={() => toggleRole(r.id)} />
                  <span>{r.name}</span>
                </label>
              ))}
            </fieldset>
            <div className="form-actions">
              <button type="button" className="button button-ghost" onClick={() => setModal(null)}>Cancel</button>
              <button type="submit" className="button button-primary" disabled={saving}>{saving ? 'Saving…' : 'Save'}</button>
            </div>
          </form>
        </Modal>
      ) : null}
    </div>
  );
}
