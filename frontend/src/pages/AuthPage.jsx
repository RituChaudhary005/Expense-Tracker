import { useState } from 'react';
import { Link, Navigate, useNavigate } from 'react-router-dom';
import Field from '../components/Field';
import { useAuth } from '../context/AuthContext';
import { errorMessage, login, register } from '../services/api';

// One page for both "log in" and "create account"; `mode` decides which one.
export default function AuthPage({ mode }) {
    const isRegister = mode === 'register';
    const { user, signIn } = useAuth();
    const navigate = useNavigate();
    const [name, setName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [errors, setErrors] = useState({});
    const [serverError, setServerError] = useState('');

    if (user) return <Navigate to="/" replace />;

    function validate() {
        const found = {};
        if (isRegister && !name.trim()) found.name = 'Enter your name.';
        if (!/^\S+@\S+\.\S+$/.test(email)) found.email = 'Enter an email like name@example.com.';
        if (!password) found.password = 'Enter your password.';
        else if (isRegister && password.length < 8) found.password = 'Use at least 8 characters.';
        return found;
    }

    async function submit(event) {
        event.preventDefault();
        const found = validate();
        setErrors(found);
        if (Object.keys(found).length > 0) return;

        try {
            signIn(isRegister ? await register(name, email, password) : await login(email, password));
            navigate('/');
        } catch (e) {
            setServerError(errorMessage(e));
        }
    }

    return (
        <div className="auth">
            <div className="auth-art">
                <p className="logo">Kharcha</p>
                <p className="slogan">See where your month went.</p>
                <div className="strip" aria-hidden="true">
                    <span style={{ width: '46%', background: '#8b74ff' }} />
                    <span style={{ width: '19%', background: '#ff5d73' }} />
                    <span style={{ width: '12%', background: '#ffb627' }} />
                    <span style={{ width: '8%', background: '#2fd3a4' }} />
                    <span style={{ width: '6%', background: '#ff7be0' }} />
                </div>
                <p>Log what you spend and watch the bar fill up.</p>
            </div>

            <main className="auth-form">
                <form onSubmit={submit} noValidate>
                    <h1>{isRegister ? 'Create your account' : 'Welcome back'}</h1>
                    {isRegister && (
                        <Field label="Name" error={errors.name}>
                            <input value={name} onChange={(e) => setName(e.target.value)} />
                        </Field>
                    )}
                    <Field label="Email" error={errors.email}>
                        <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} />
                    </Field>
                    <Field label="Password" error={errors.password}>
                        <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} />
                    </Field>
                    {serverError && <p className="form-error" role="alert">{serverError}</p>}
                    <button className="button wide">{isRegister ? 'Create account' : 'Log in'}</button>
                    <p className="switch">
                        {isRegister ? 'Already have an account? ' : 'New here? '}
                        <Link to={isRegister ? '/login' : '/register'}>{isRegister ? 'Log in' : 'Create an account'}</Link>
                    </p>
                </form>
            </main>
        </div>
    );
}
