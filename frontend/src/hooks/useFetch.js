import { useEffect, useState } from 'react';
import { errorMessage } from '../services/api';

// Loads data and tracks the three states every screen needs: loading, error, data.
// It loads again whenever something in `deps` changes (for example the month).
export default function useFetch(load, deps) {
    const [state, setState] = useState({ data: null, error: '', loading: true });
    const [tries, setTries] = useState(0);

    useEffect(() => {
        let ignore = false; // if the month changes mid-request, throw the old answer away
        setState((s) => ({ ...s, loading: true, error: '' }));
        load()
            .then((data) => !ignore && setState({ data, error: '', loading: false }))
            .catch((e) => !ignore && setState({ data: null, error: errorMessage(e), loading: false }));
        return () => {
            ignore = true;
        };
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [...deps, tries]);

    return { ...state, reload: () => setTries((t) => t + 1) };
}
