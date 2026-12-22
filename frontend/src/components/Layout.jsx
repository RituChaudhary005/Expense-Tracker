import { NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Layout() {
    const { user, signOut } = useAuth();

    return (
        <div className="shell">
            <aside className="sidebar">
                <p className="logo">Kharcha</p>
                <nav>
                    <NavLink to="/" end>Overview</NavLink>
                    <NavLink to="/expenses">Expenses</NavLink>
                    <NavLink to="/categories">Categories</NavLink>
                </nav>
                <div className="who">
                    <strong>{user.name}</strong>
                    <button type="button" className="link" onClick={signOut}>Log out</button>
                </div>
            </aside>
            <main className="content">
                <Outlet />
            </main>
        </div>
    );
}
