window.DrainGuardMap = (function () {
    const severityColors = {
        Critical: '#d92d20',
        High: '#f79009',
        Medium: '#0284c7',
        Low: '#16a34a'
    };

    function escapeHtml(text) {
        const div = document.createElement('div');
        div.innerText = text || '';
        return div.innerHTML;
    }

    function createPopupHtml(m) {
        return `
            <div style="min-width:220px;font-family:Segoe UI,sans-serif;">
                <div style="font-weight:700;margin-bottom:4px;">#${m.reportId} &bull; ${escapeHtml(m.areaName)}</div>
                <div style="font-size:12px;color:#475569;margin-bottom:4px;">${escapeHtml(m.address || 'Dhaka Location')}</div>
                <div style="font-size:13px;margin-bottom:6px;">${escapeHtml(m.description)}</div>
                <div style="font-size:12px;margin-bottom:6px;">
                    <strong>Priority:</strong> ${m.priorityScore}/100 (${escapeHtml(m.priorityCategory)})<br/>
                    <strong>Severity:</strong> ${escapeHtml(m.severity)} &bull; <strong>Status:</strong> ${escapeHtml(m.status)}
                </div>
                <a href="${m.detailsUrl}" style="display:inline-block;padding:4px 10px;background:#0b5d68;color:#fff;text-decoration:none;border-radius:5px;font-size:12px;">View Lifecycle</a>
            </div>`;
    }

    function initExplorer(config) {
        const container = document.getElementById(config.elementId);
        if (!container) return;

        if (config.hasGoogleKey && window.google && window.google.maps) {
            initGoogleExplorer(container, config);
        } else {
            initLeafletExplorer(container, config);
        }
    }

    function initGoogleExplorer(container, config) {
        const map = new google.maps.Map(container, {
            center: { lat: config.centerLat, lng: config.centerLng },
            zoom: config.zoom || 12
        });

        let reportMarkers = [];
        let riskCircles = [];
        let drainMarkers = [];
        const infoWindow = new google.maps.InfoWindow();

        function loadMarkers(filters) {
            const params = new URLSearchParams();
            if (filters.areaId) params.set('areaId', filters.areaId);
            if (filters.severity) params.set('severity', filters.severity);
            if (filters.status) params.set('status', filters.status);

            fetch(`/Map/GetMarkers?${params.toString()}`)
                .then(r => r.json())
                .then(data => {
                    reportMarkers.forEach(m => m.setMap(null));
                    reportMarkers = [];

                    data.forEach(item => {
                        const color = severityColors[item.severity] || '#0284c7';
                        const marker = new google.maps.Marker({
                            position: { lat: item.latitude, lng: item.longitude },
                            map: map,
                            title: `#${item.reportId} ${item.areaName} (${item.severity})`,
                            icon: {
                                path: google.maps.SymbolPath.CIRCLE,
                                scale: 9,
                                fillColor: color,
                                fillOpacity: 0.92,
                                strokeColor: '#ffffff',
                                strokeWeight: 2
                            }
                        });
                        marker.addListener('click', () => {
                            infoWindow.setContent(createPopupHtml(item));
                            infoWindow.open(map, marker);
                        });
                        reportMarkers.push(marker);
                    });

                    if (config.onMarkersLoaded) config.onMarkersLoaded(data);
                });
        }

        function loadRiskLayer(showRisk, showDrains) {
            riskCircles.forEach(c => c.setMap(null));
            drainMarkers.forEach(d => d.setMap(null));
            riskCircles = [];
            drainMarkers = [];

            if (!showRisk && !showDrains) return;

            fetch('/Map/GetRiskLayer')
                .then(r => r.json())
                .then(data => {
                    if (showRisk && data.riskZones) {
                        data.riskZones.forEach(z => {
                            const color = severityColors[z.riskLevel] || '#0284c7';
                            const circle = new google.maps.Circle({
                                strokeColor: color,
                                strokeOpacity: 0.7,
                                strokeWeight: 2,
                                fillColor: color,
                                fillOpacity: 0.16,
                                map: map,
                                center: { lat: z.latitude, lng: z.longitude },
                                radius: 1300
                            });
                            circle.addListener('click', (e) => {
                                infoWindow.setPosition(e.latLng);
                                infoWindow.setContent(`<strong>${escapeHtml(z.areaName)} (${escapeHtml(z.wardNumber)})</strong><br/>AI Risk: <strong>${z.riskScore}/100 (${escapeHtml(z.riskLevel)})</strong><br/><small>${escapeHtml(z.explanation)}</small>`);
                                infoWindow.open(map);
                            });
                            riskCircles.push(circle);
                        });
                    }
                    if (showDrains && data.drainMarkers) {
                        data.drainMarkers.forEach(d => {
                            const color = d.healthScore >= 75 ? '#16a34a' : d.healthScore >= 45 ? '#f79009' : '#d92d20';
                            const marker = new google.maps.Marker({
                                position: { lat: d.latitude, lng: d.longitude },
                                map: map,
                                title: `${d.referenceCode} Health: ${d.healthScore}/100`,
                                icon: {
                                    path: google.maps.SymbolPath.BACKWARD_CLOSED_ARROW,
                                    scale: 5,
                                    fillColor: color,
                                    fillOpacity: 1,
                                    strokeColor: '#0f172a',
                                    strokeWeight: 1
                                }
                            });
                            marker.addListener('click', () => {
                                infoWindow.setContent(`<strong>Drain ${escapeHtml(d.referenceCode)}</strong><br/>${escapeHtml(d.drainName)}<br/>Health Score: <strong>${d.healthScore}/100</strong> (${escapeHtml(d.condition)})`);
                                infoWindow.open(map, marker);
                            });
                            drainMarkers.push(marker);
                        });
                    }
                });
        }

        window.DrainGuardReloadMap = loadMarkers;
        window.DrainGuardToggleRiskLayer = loadRiskLayer;
        loadMarkers(config.initialFilters || {});
        loadRiskLayer(true, true);
    }

    function initLeafletExplorer(container, config) {
        if (!window.L) {
            container.innerHTML = '<div class="p-4 text-center text-muted">Map library could not load offline. Coordinates and report list remain fully functional.</div>';
            return;
        }

        const map = L.map(container).setView([config.centerLat, config.centerLng], config.zoom || 12);
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; OpenStreetMap contributors'
        }).addTo(map);

        const riskLayer = L.layerGroup().addTo(map);
        const drainLayer = L.layerGroup().addTo(map);
        const reportLayer = L.layerGroup().addTo(map);

        function loadMarkers(filters) {
            const params = new URLSearchParams();
            if (filters.areaId) params.set('areaId', filters.areaId);
            if (filters.severity) params.set('severity', filters.severity);
            if (filters.status) params.set('status', filters.status);

            fetch(`/Map/GetMarkers?${params.toString()}`)
                .then(r => r.json())
                .then(data => {
                    reportLayer.clearLayers();
                    data.forEach(item => {
                        const color = severityColors[item.severity] || '#0284c7';
                        const marker = L.circleMarker([item.latitude, item.longitude], {
                            radius: 9,
                            fillColor: color,
                            color: '#ffffff',
                            weight: 2,
                            opacity: 1,
                            fillOpacity: 0.95
                        });
                        marker.bindPopup(createPopupHtml(item));
                        marker.addTo(reportLayer);
                    });

                    if (data.length > 0 && filters.areaId) {
                        map.setView([data[0].latitude, data[0].longitude], 14);
                    }
                    if (config.onMarkersLoaded) config.onMarkersLoaded(data);
                });
        }

        function loadRiskLayer(showRisk, showDrains) {
            riskLayer.clearLayers();
            drainLayer.clearLayers();
            if (!showRisk && !showDrains) return;

            fetch('/Map/GetRiskLayer')
                .then(r => r.json())
                .then(data => {
                    if (showRisk && data.riskZones) {
                        data.riskZones.forEach(z => {
                            const color = severityColors[z.riskLevel] || '#0284c7';
                            const circle = L.circle([z.latitude, z.longitude], {
                                color: color,
                                weight: 2,
                                fillColor: color,
                                fillOpacity: 0.16,
                                radius: 1300
                            });
                            circle.bindPopup(`
                                <div style="font-family:Segoe UI,sans-serif;min-width:200px;">
                                    <strong>${escapeHtml(z.areaName)} (${escapeHtml(z.wardNumber)})</strong><br/>
                                    AI Waterlogging Risk: <strong>${z.riskScore}/100 (${escapeHtml(z.riskLevel)})</strong><br/>
                                    <span style="font-size:12px;color:#475569;">${escapeHtml(z.explanation)}</span>
                                </div>`);
                            circle.addTo(riskLayer);
                        });
                    }
                    if (showDrains && data.drainMarkers) {
                        data.drainMarkers.forEach(d => {
                            const color = d.healthScore >= 75 ? '#16a34a' : d.healthScore >= 45 ? '#f79009' : '#d92d20';
                            const m = L.circleMarker([d.latitude, d.longitude], {
                                radius: 6,
                                fillColor: color,
                                color: '#0f172a',
                                weight: 2,
                                fillOpacity: 1
                            });
                            m.bindPopup(`
                                <div style="font-family:Segoe UI,sans-serif;">
                                    <strong>Drain ${escapeHtml(d.referenceCode)}</strong><br/>
                                    ${escapeHtml(d.drainName)}<br/>
                                    Health Score: <strong>${d.healthScore}/100</strong> (${escapeHtml(d.condition)})
                                </div>`);
                            m.addTo(drainLayer);
                        });
                    }
                });
        }

        window.DrainGuardReloadMap = loadMarkers;
        window.DrainGuardToggleRiskLayer = loadRiskLayer;
        loadMarkers(config.initialFilters || {});
        loadRiskLayer(true, true);
    }

    function initLocationPicker(config) {
        const container = document.getElementById(config.elementId);
        const latInput = document.getElementById(config.latInputId);
        const lngInput = document.getElementById(config.lngInputId);
        if (!container || !latInput || !lngInput) return;

        const initLat = parseFloat(latInput.value) || 23.8103;
        const initLng = parseFloat(lngInput.value) || 90.4125;

        function updateCoords(lat, lng) {
            latInput.value = lat.toFixed(6);
            lngInput.value = lng.toFixed(6);
            if (config.onChange) config.onChange(lat, lng);
        }

        if (config.hasGoogleKey && window.google && window.google.maps) {
            const map = new google.maps.Map(container, {
                center: { lat: initLat, lng: initLng },
                zoom: 14
            });
            const marker = new google.maps.Marker({
                position: { lat: initLat, lng: initLng },
                map: map,
                draggable: true
            });
            map.addListener('click', (e) => {
                marker.setPosition(e.latLng);
                updateCoords(e.latLng.lat(), e.latLng.lng());
            });
            marker.addListener('dragend', (e) => {
                updateCoords(e.latLng.lat(), e.latLng.lng());
            });
            window.DrainGuardSetPickerCoords = (lat, lng) => {
                const pos = { lat: lat, lng: lng };
                marker.setPosition(pos);
                map.setCenter(pos);
                updateCoords(lat, lng);
            };
        } else if (window.L) {
            const map = L.map(container).setView([initLat, initLng], 14);
            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                maxZoom: 19,
                attribution: '&copy; OpenStreetMap contributors'
            }).addTo(map);
            const marker = L.marker([initLat, initLng], { draggable: true }).addTo(map);
            map.on('click', (e) => {
                marker.setLatLng(e.latlng);
                updateCoords(e.latlng.lat, e.latlng.lng);
            });
            marker.on('dragend', () => {
                const pos = marker.getLatLng();
                updateCoords(pos.lat, pos.lng);
            });
            window.DrainGuardSetPickerCoords = (lat, lng) => {
                marker.setLatLng([lat, lng]);
                map.setView([lat, lng], 15);
                updateCoords(lat, lng);
            };
        }
    }

    return {
        initExplorer,
        initLocationPicker
    };
})();
