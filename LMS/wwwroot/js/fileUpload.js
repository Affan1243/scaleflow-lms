export async function uploadFileById(elementId, folder) {
    const inputElement = document.getElementById(elementId);
    if (!inputElement || !inputElement.files || inputElement.files.length === 0) {
        return "";
    }
    const file = inputElement.files[0];
    const formData = new FormData();
    formData.append("file", file);
    formData.append("folder", folder);

    const response = await fetch("/api/upload", {
        method: "POST",
        body: formData
    });

    if (response.ok) {
        const result = await response.json();
        return result.url;
    } else {
        throw new Error("Upload failed: " + response.statusText);
    }
}
window.uploadFileById = uploadFileById;

export function initFileUpload(elementId, dotNetRef, folder, sectionId = null) {
    const inputElement = document.getElementById(elementId);
    if (!inputElement || inputElement.hasUploadListener) return;

    inputElement.hasUploadListener = true;
    inputElement.addEventListener("change", async () => {
        if (!inputElement.files || inputElement.files.length === 0) {
            return;
        }

        const file = inputElement.files[0];
        const formData = new FormData();
        formData.append("file", file);
        formData.append("folder", folder);

        try {
            await dotNetRef.invokeMethodAsync("OnUploadStarted", sectionId);

            const response = await fetch("/api/upload", {
                method: "POST",
                body: formData
            });

            if (response.ok) {
                const result = await response.json();
                await dotNetRef.invokeMethodAsync("OnUploaded", sectionId, result.url);
            } else {
                await dotNetRef.invokeMethodAsync("OnUploadFailed", sectionId, "Upload failed: " + response.statusText);
            }
        } catch (error) {
            await dotNetRef.invokeMethodAsync("OnUploadFailed", sectionId, "Upload failed: " + error.message);
        }
    });
}
window.initFileUpload = initFileUpload;
