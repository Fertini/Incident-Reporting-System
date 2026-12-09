// Evidence downloads.
// Chrome / Edge / Opera: a native "Save as" dialog opens in the Downloads folder and the user can pick any folder
// (the browser remembers the last folder they chose). Firefox / Safari: a normal browser download.

(() => {
    const supported = "showSaveFilePicker" in window && window.isSecureContext;   // https or localhost only
    const safeName = (name) => (name || "evidence").replace(/[\\/:*?"<>|]/g, "_").trim() || "evidence";

    document.addEventListener("click", async (event) => {
        const link = event.target.closest("a[data-evidence-download]");
        if (!link || !supported) return;                                   
        if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey) return;

        event.preventDefault();
        const url = link.href;
        const name = safeName(link.dataset.filename);
        const mime = link.dataset.contentType;
        const ext = name.includes(".") ? "." + name.split(".").pop().toLowerCase() : "";

        let handle;
        try {
            // open save file picker from browser.
            handle = await window.showSaveFilePicker({
                suggestedName: name,
                startIn: "downloads",
                id: "evidence-downloads",
                ...(mime && ext ? { types: [{ description: "Evidence file", accept: { [mime]: [ext] } }] } : {}),
            });
        } catch (err) {
            if (err.name === "AbortError") return;                          // user cancelled the dialog
            window.location.href = url;                                     // picker failed: normal download
            return;
        }

        try {
            const response = await fetch(url, { credentials: "same-origin" });
            if (!response.ok || response.redirected) throw new Error("Download failed");
            await response.body.pipeTo(await handle.createWritable());      // streams the file into the chosen location
        } catch {
            try { await handle.remove?.(); } catch { /* ignore */ }         // don't leave an empty file behind
            window.location.href = url;                                     // the server explains what went wrong
        }
    });
})();
