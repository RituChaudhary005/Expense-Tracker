// A label, an input and its error message, wrapped together.
export default function Field({ label, error, children }) {
    return (
        <label className={error ? 'field invalid' : 'field'}>
            <span>{label}</span>
            {children}
            {error && <em role="alert">{error}</em>}
        </label>
    );
}
