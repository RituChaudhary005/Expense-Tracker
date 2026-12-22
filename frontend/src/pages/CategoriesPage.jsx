import { useState } from 'react';
import Field from '../components/Field';
import useFetch from '../hooks/useFetch';
import { deleteCategory, errorMessage, getCategories, saveCategory } from '../services/api';

const COLORS = ['#5B3DF5', '#E8890C', '#E5484D', '#0E9F77', '#C93BAF', '#1687D9'];

export default function CategoriesPage() {
    const { data, error, loading, reload } = useFetch(getCategories, []);
    const [editing, setEditing] = useState(null); // null = form hidden, {} = adding, category = editing
    const [message, setMessage] = useState('');

    async function remove(category) {
        if (!window.confirm(`Delete the ${category.name} category?`)) return;
        try {
            await deleteCategory(category.id);
            setMessage('');
            reload();
        } catch (e) {
            setMessage(errorMessage(e)); // e.g. "Food still has expenses..."
        }
    }

    function saved() {
        setEditing(null);
        setMessage('');
        reload();
    }

    return (
        <>
            <header className="page-header">
                <h1>Categories</h1>
                <button type="button" className="button" onClick={() => setEditing({})}>+ Add category</button>
            </header>

            {editing && <CategoryForm key={editing.id ?? 'new'} category={editing.id ? editing : null}
                onSaved={saved} onCancel={() => setEditing(null)} />}

            {message && <p className="form-error" role="alert">{message}</p>}
            {error && (
                <div className="status" role="alert">
                    <p>{error}</p>
                    <button type="button" className="button" onClick={reload}>Try again</button>
                </div>
            )}
            {!data && loading && <p className="status">Loading…</p>}

            <ul className="tiles">
                {data?.map((c) => (
                    <li key={c.id} style={{ '--c': c.color }}>
                        <h2>{c.name}</h2>
                        <div>
                            <button type="button" className="link" onClick={() => setEditing(c)}>Edit</button>
                            <button type="button" className="link" onClick={() => remove(c)}>Delete</button>
                        </div>
                    </li>
                ))}
            </ul>
        </>
    );
}

function CategoryForm({ category, onSaved, onCancel }) {
    const [name, setName] = useState(category?.name ?? '');
    const [color, setColor] = useState(category?.color ?? COLORS[0]);
    const [errors, setErrors] = useState({});
    const [serverError, setServerError] = useState('');

    async function submit(event) {
        event.preventDefault();
        if (!name.trim()) {
            setErrors({ name: 'Name the category.' });
            return;
        }
        try {
            await saveCategory({ id: category?.id, name, color });
            onSaved();
        } catch (e) {
            setServerError(errorMessage(e));
        }
    }

    return (
        <form className="panel form" onSubmit={submit} noValidate>
            <h2>{category ? 'Edit category' : 'Add category'}</h2>
            <Field label="Name" error={errors.name}>
                <input maxLength="30" autoFocus value={name} onChange={(e) => setName(e.target.value)} />
            </Field>
            <div className="chips">
                <p>Colour</p>
                {COLORS.map((c) => (
                    <button key={c} type="button" aria-label={c} aria-pressed={color === c}
                        className={color === c ? 'swatch on' : 'swatch'} style={{ background: c }} onClick={() => setColor(c)} />
                ))}
            </div>
            {serverError && <p className="form-error" role="alert">{serverError}</p>}
            <div className="form-actions">
                <button type="button" className="button quiet" onClick={onCancel}>Cancel</button>
                <button className="button">{category ? 'Save changes' : 'Add category'}</button>
            </div>
        </form>
    );
}
