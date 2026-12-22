document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("outfitAnalysisForm");
    const imageInput = document.getElementById("outfitImage");
    const browseButton = document.getElementById("browseButton");
    const dropZone = document.getElementById("dropZone");
    const uploadPlaceholder = document.getElementById("uploadPlaceholder");
    const previewContainer = document.getElementById("imagePreviewContainer");
    const imagePreview = document.getElementById("imagePreview");
    const selectedFileName = document.getElementById("selectedFileName");
    const removeButton = document.getElementById("removeImageButton");
    const occasion = document.getElementById("occasion");
    const analyseButton = document.getElementById("analyseButton");
    const uploadError = document.getElementById("uploadError");

    if (!form) {
        return;
    }

    const maximumFileSize = 5 * 1024 * 1024;

    const allowedFileTypes = [
        "image/jpeg",
        "image/png"
    ];

    const allowedExtensions = [
        "jpg",
        "jpeg",
        "png"
    ];

    let selectedFile = null;
    let previewUrl = null;
    let isAnalysing = false;


    // Open the file selection window

    browseButton.addEventListener("click", function () {

        if (!isAnalysing) {

            imageInput.click();

        }

    });


    // Handle file selection

    imageInput.addEventListener("change", function () {

        if (!isAnalysing && imageInput.files.length > 0) {

            selectImage(imageInput.files[0]);

        }

    });


    // Drag-and-drop functionality

    dropZone.addEventListener("dragover", function (event) {

        event.preventDefault();

        if (!isAnalysing) {

            dropZone.classList.add("drag-over");

        }

    });


    dropZone.addEventListener("dragleave", function () {

        dropZone.classList.remove("drag-over");

    });


    dropZone.addEventListener("drop", function (event) {

        event.preventDefault();

        dropZone.classList.remove("drag-over");

        if (isAnalysing) {

            return;

        }

        const files = event.dataTransfer.files;

        if (files.length !== 1) {

            showError("Please select one photograph at a time.");

            return;

        }

        selectImage(files[0]);

    });


    // Validate and select the image

    function selectImage(file) {

        clearError();

        const extension = file.name
            .split(".")
            .pop()
            .toLowerCase();

        if (!allowedFileTypes.includes(file.type) ||
            !allowedExtensions.includes(extension)) {

            resetImage();

            showError("Only JPG, JPEG and PNG images are supported.");

            return;

        }

        if (file.size === 0) {

            resetImage();

            showError("The selected photograph is empty.");

            return;

        }

        if (file.size > maximumFileSize) {

            resetImage();

            showError("The image must not exceed 5 MB.");

            return;

        }

        resetImage();

        selectedFile = file;

        const transfer = new DataTransfer();

        transfer.items.add(file);

        imageInput.files = transfer.files;

        previewUrl = URL.createObjectURL(file);

        imagePreview.src = previewUrl;

        selectedFileName.textContent = file.name;

        uploadPlaceholder.hidden = true;

        previewContainer.hidden = false;

        updateAnalyseButton();

    }


    // Handle an unreadable image

    imagePreview.addEventListener("error", function () {

        if (selectedFile !== null && !isAnalysing) {

            resetImage();

            showError("The selected photograph could not be opened.");

        }

    });


    // Remove the selected photograph

    removeButton.addEventListener("click", function () {

        if (!isAnalysing) {

            resetImage();

            clearError();

        }

    });


    function resetImage() {

        selectedFile = null;

        imageInput.value = "";

        imagePreview.removeAttribute("src");

        if (previewUrl !== null) {

            URL.revokeObjectURL(previewUrl);

            previewUrl = null;

        }

        selectedFileName.textContent = "";

        previewContainer.hidden = true;

        uploadPlaceholder.hidden = false;

        updateAnalyseButton();

    }


    // Handle occasion selection

    occasion.addEventListener("change", function () {

        updateAnalyseButton();

    });


    // Enable the button only when the form is ready

    function updateAnalyseButton() {

        analyseButton.disabled =
            selectedFile === null ||
            occasion.value === "" ||
            isAnalysing;

    }


    // Display validation feedback

    function showError(message) {

        uploadError.textContent = message;

        uploadError.hidden = false;

    }


    function clearError() {

        uploadError.textContent = "";

        uploadError.hidden = true;

    }


    // Control the analysis loading state

    function setLoading(loading) {

        isAnalysing = loading;

        imageInput.disabled = loading;

        browseButton.disabled = loading;

        removeButton.disabled = loading;

        occasion.disabled = loading;

        if (loading) {

            analyseButton.textContent = "Analysing your outfit...";

        }
        else {

            analyseButton.textContent = "Analyse my outfit";

        }

        updateAnalyseButton();

    }


    // Submit the outfit to the REST API

    form.addEventListener("submit", async function (event) {

        event.preventDefault();

        if (isAnalysing) {

            return;

        }

        clearError();

        if (selectedFile === null) {

            showError("Please select an outfit photograph.");

            return;

        }

        if (occasion.value === "") {

            showError("Please select an occasion.");

            return;

        }


        // Retrieve the antiforgery token

        const tokenInput = form.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        if (!tokenInput || !tokenInput.value) {

            showError("Security verification failed. Please refresh the page.");

            return;

        }


        // Prepare the multipart form data

        const formData = new FormData();

        formData.append("Image", selectedFile);

        formData.append("Occasion", occasion.value);


        // Prevent duplicate submissions

        setLoading(true);

        try {

            const response = await fetch("/api/analyse", {

                method: "POST",

                credentials: "same-origin",

                headers: {

                    "X-CSRF-TOKEN": tokenInput.value

                },

                body: formData

            });


            // Handle an expired or missing authentication cookie

            if (response.status === 401) {

                showError(
                    "Your session has expired. Please sign in again."
                );

                return;

            }


            // Read the API response

            const contentType =
                response.headers.get("content-type") || "";

            let result = null;

            if (contentType.includes("application/json") ||
                contentType.includes("+json")) {

                result = await response.json();

            }


            // Handle unsuccessful requests

            if (!response.ok) {

                if (result && result.message) {

                    showError(result.message);

                }
                else if (response.status === 400) {

                    showError(
                        "The request was invalid. Please check your image or refresh the page."
                    );

                }
                else {

                    showError(
                        "The analysis could not be completed. Please try again."
                    );

                }

                return;

            }


            // Validate the successful response

            if (!result || !result.feedback || !result.id) {

                showError(
                    "The server returned an unexpected response."
                );

                return;

            }


            // Temporary success output for integration testing

            console.log("FitCheck analysis successful.");

            console.log(result);

            alert(
                "Your outfit analysis was completed successfully!"
            );

            resetImage();

            occasion.value = "";

        }
        catch (error) {

            console.error("FitCheck analysis error:", error);

            showError(
                "Unable to complete the request. Please check your connection and try again."
            );

        }
        finally {

            setLoading(false);

        }

    });


    // Set the initial button state

    updateAnalyseButton();

});