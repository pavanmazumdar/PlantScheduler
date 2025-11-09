import React, { Component } from 'react';
import './App.css';

export default class App extends Component {
    constructor(props) {
        super(props);
        this.state = {
            plants: [],
            loading: false,
            message: '',
            form: {
                PlantName: '',
                Description: '',
                Room: 0,
                Location: 0,
                Landmark: '',
                IsAffectedByRain: false,
            }
        };

        this.userId = 'PavanTestUser';
    }

    componentDidMount() {
        // load existing plants on open
        this.listPlants();
    }

    render() {
        const { plants, loading, message, form } = this.state;

        return (
            <div className="app-root">
                <header className="app-header">
                    <h1>Plant Scheduler</h1>
                    <p className="subtitle">A small demo: create and list plants (local, in-memory)</p>
                </header>

                <main className="container">
                    <section className="card">
                        <h2>Create a new plant</h2>
                        <form className="plant-form" onSubmit={e => { e.preventDefault(); this.createPlant(); }}>
                            <div className="form-row">
                                <label>Plant Name</label>
                                <input value={form.PlantName} onChange={e => this.updateForm('PlantName', e.target.value)} required />
                            </div>

                            <div className="form-row">
                                <label>Description</label>
                                <input value={form.Description} onChange={e => this.updateForm('Description', e.target.value)} />
                            </div>

                            <div className="form-row two-cols">
                                <div>
                                    <label>Room</label>
                                    <select value={form.Room} onChange={e => this.updateForm('Room', Number(e.target.value))}>
                                        <option value={0}>drawing</option>
                                        <option value={1}>recreation</option>
                                        <option value={2}>kitchen</option>
                                    </select>
                                </div>
                                <div>
                                    <label>Location</label>
                                    <select value={form.Location} onChange={e => this.updateForm('Location', Number(e.target.value))}>
                                        <option value={0}>indoor</option>
                                        <option value={1}>outdoor</option>
                                    </select>
                                </div>
                            </div>

                            <div className="form-row">
                                <label>Landmark</label>
                                <input value={form.Landmark} onChange={e => this.updateForm('Landmark', e.target.value)} />
                            </div>

                            <div className="form-row checkbox-row">
                                <label>
                                    <input type="checkbox" checked={form.IsAffectedByRain} onChange={e => this.updateForm('IsAffectedByRain', e.target.checked)} /> Affected by rain
                                </label>
                            </div>

                            <div className="form-actions">
                                <button type="submit" className="primary" disabled={loading}>Create Plant</button>
                                <button type="button" onClick={() => this.listPlants()} disabled={loading}>Refresh List</button>
                            </div>
                        </form>

                        {message && <div className="message">{message}</div>}
                    </section>

                    <section className="card">
                        <h2>Plants for <span className="muted">{this.userId}</span></h2>
                        {loading && <div>Loading...</div>}
                        {!loading && plants.length === 0 && <div className="muted">No plants found.</div>}
                        <ul className="plant-list">
                            {plants.map((p, idx) => <li key={idx} className="plant-item">{p}</li>)}
                        </ul>
                    </section>
                </main>

                <footer className="footer">Demo uses in-memory data; restart clears data.</footer>
            </div>
        );
    }

    updateForm(field, value) {
        this.setState(prev => ({ form: { ...prev.form, [field]: value } }));
    }

    async listPlants() {
        this.setState({ loading: true, message: '' });
        try {
            const res = await fetch(`/api/v1/plants/${encodeURIComponent(this.userId)}/all`);
            if (!res.ok) throw new Error(`HTTP ${res.status}`);
            const data = await res.json();
            this.setState({ plants: data, loading: false });
        } catch (err) {
            this.setState({ loading: false, message: 'Failed to list plants: ' + err.message });
        }
    }

    async createPlant() {
        this.setState({ loading: true, message: '' });
        try {
            const { form } = this.state;
            if (!form.PlantName) {
                this.setState({ loading: false, message: 'Please enter a plant name.' });
                return;
            }

            const body = {
                PlantName: form.PlantName,
                Description: form.Description,
                Room: form.Room,
                Location: form.Location,
                Landmark: form.Landmark,
                WaterAfter: [1,1,1,1,1,1,1,1,1,1,1,1],
                IsAffectedByRain: form.IsAffectedByRain
            };

            const res = await fetch(`/api/v1/plants/${encodeURIComponent(this.userId)}/${encodeURIComponent(form.PlantName)}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(body)
            });

            if (!res.ok) {
                const txt = await res.text().catch(() => '');
                throw new Error(`HTTP ${res.status} ${txt}`);
            }

            this.setState({ message: `Created plant ${form.PlantName}`, form: { PlantName: '', Description: '', Room: 0, Location:0, Landmark:'', IsAffectedByRain:false } });
            await this.listPlants();
        } catch (err) {
            this.setState({ loading: false, message: 'Failed to create plant: ' + err.message });
        }
    }
}
