/* Keep the public flight journey separate from the agent workspace in this browser. */
(function (root) {
    'use strict';
    function createSafeStorage(type) {
        var mem = {};
        return {
            getItem: function (key) {
                try {
                    if (root && root[type]) {
                        var val = root[type].getItem('b2c-flight:' + key);
                        if (val !== null && val !== undefined) return val;
                        return root[type].getItem(key);
                    }
                } catch (e) {}
                return mem[key] !== undefined ? mem[key] : null;
            },
            setItem: function (key, value) {
                try {
                    if (root && root[type]) {
                        root[type].setItem('b2c-flight:' + key, value);
                        root[type].setItem(key, value);
                    }
                } catch (e) {}
                mem[key] = value;
            },
            removeItem: function (key) {
                try {
                    if (root && root[type]) {
                        root[type].removeItem('b2c-flight:' + key);
                        root[type].removeItem(key);
                    }
                } catch (e) {}
                delete mem[key];
            }
        };
    }
    root.B2CFlightSessionStorage = createSafeStorage('sessionStorage');
    root.B2CFlightLocalStorage = createSafeStorage('localStorage');
})(typeof window !== 'undefined' ? window : this);
