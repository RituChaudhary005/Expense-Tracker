import { createContext, useContext, useState } from 'react';

const AuthContext = createContext(null);

// Holds the logged-in user ({ token, name }) so any component can read it.
export function AuthProvider({ children }) {
    const [user, setUser] = useState(() => JSON.parse(localStorage.getItem('user')));

    function signIn(session) {
        localStorage.setItem('user', JSON.stringify(session));
        setUser(session);
    }

    function signOut() {
        localStorage.removeItem('user');
        setUser(null);
    }

    return <AuthContext.Provider value={{ user, signIn, signOut }}>{children}</AuthContext.Provider>;
}

export const useAuth = () => useContext(AuthContext);
