import { useState } from 'react';

// Remembers which month is being viewed, and moves it back or forward.
export default function useMonth() {
    const now = new Date();
    const [value, setValue] = useState({ year: now.getFullYear(), month: now.getMonth() + 1 });

    function move(by) {
        const date = new Date(value.year, value.month - 1 + by, 1);
        setValue({ year: date.getFullYear(), month: date.getMonth() + 1 });
    }

    return { ...value, move };
}
