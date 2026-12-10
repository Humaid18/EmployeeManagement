// Employee form behaviour: pincode lookup, photo preview, experience rows.
$(function () {
    var $form = $('#employeeForm');
    var $pincode = $('#Pincode');
    var $city = $('#CityId');
    var $state = $('#StateName');
    var $country = $('#CountryName');
    var $pincodeMessage = $('#pincodeMessage');
    var lookupUrl = $pincode.data('lookup-url');
    var pincodePattern = /^[1-9][0-9]{5}$/;
    var $pincodeInfo = $('#pincodeInfo');

    // ---------------------------------------------------------
    // 1. Cascading location: Pincode -> City -> State + Country
    // ---------------------------------------------------------
    function clearLocation() {
        $city.empty().append($('<option>').val('').text('-- Select City --'));
        $state.val('');
        $country.val('');
    }

    function loadCities(pin) {
        $.getJSON(lookupUrl, { pincode: pin })
            .done(function (result) {
                // Ignore the response if the user has already changed the pincode
                if ($.trim($pincode.val()) !== pin) return;

                if (!result.success) {
                    $pincodeMessage.text(result.message);
                    return;
                }

                $.each(result.cities, function (_, c) {
                    $('<option>')
                        .val(c.id)
                        .text(c.name)
                        .attr('data-state', c.state)
                        .attr('data-country', c.country)
                        .appendTo($city);
                });

               
                if (result.cities.length === 1) {
                    $city.val(result.cities[0].id).trigger('change');
                } else {
                    $pincodeInfo.text(result.cities.length + ' cities found for this pincode. Please select one.');
                }
            })
            .fail(function () {
                if ($.trim($pincode.val()) === pin) {
                    $pincodeMessage.text('Could not load location details. Please try again.');
                }
            });
    }

    // Typing in the pincode box clears the old location and looks up the new one
    $pincode.on('input', function () {
        clearLocation();
        $pincodeMessage.text('');
        $pincodeInfo.text('');

        var pin = $.trim($pincode.val());
        if (pincodePattern.test(pin)) {
            loadCities(pin);
        }
    });

    // City chosen -> fill State and Country
    $city.on('change', function () {
        var $selected = $city.find('option:selected');
        $state.val($selected.attr('data-state') || '');
        $country.val($selected.attr('data-country') || '');

        if ($selected.val()) {
            $pincodeInfo.text($selected.text() + ', ' + $selected.attr('data-state') + ', ' + $selected.attr('data-country'));
        } else {
            $pincodeInfo.text('');
        }
    });

    // ---------------------------------------------------------
    // 2. Photo preview + client-side check (server validates again)
    // ---------------------------------------------------------
    var $photo = $('#Photo');
    var $preview = $('#photoPreview');
    var $photoError = $('#photoError');
    var maxBytes = 2 * 1024 * 1024;

    function resetPreview() {
        var original = $preview.data('original');
        if (original) {
            $preview.attr('src', original).removeClass('d-none');
        } else {
            $preview.attr('src', '').addClass('d-none');
        }
    }

    $photo.on('change', function () {
        $photoError.text('');
        var file = this.files && this.files[0];

        if (!file) {
            resetPreview();
            return;
        }

        var extension = file.name.split('.').pop().toLowerCase();
        if ($.inArray(extension, ['jpg', 'jpeg', 'png']) === -1) {
            $photoError.text('Only JPG, JPEG and PNG files are allowed.');
            $photo.val('');
            resetPreview();
            return;
        }

        if (file.size > maxBytes) {
            $photoError.text('Photo size must not exceed 2 MB.');
            $photo.val('');
            resetPreview();
            return;
        }

        var reader = new FileReader();
        reader.onload = function (e) {
            $preview.attr('src', e.target.result).removeClass('d-none');
        };
        reader.readAsDataURL(file);
    });

    // ---------------------------------------------------------
    // 3. Experience rows: add / remove
    // ---------------------------------------------------------
    var $list = $('#experienceList');
    var $emptyMessage = $('#noExperienceMessage');

    // After adding/removing, rename fields so indexes are 0,1,2... without gaps.
    // MVC model binding needs Experiences[0], Experiences[1], ... in order.
    function reindexRows() {
        $list.find('.experience-row').each(function (index) {
            $(this).find('.row-number').text(index + 1);

            $(this).find('[name], [id], [for], [data-valmsg-for]').each(function () {
                var $el = $(this);

                $.each(['name', 'data-valmsg-for'], function (_, attr) {
                    var value = $el.attr(attr);
                    if (value) $el.attr(attr, value.replace(/Experiences\[\d+\]/, 'Experiences[' + index + ']'));
                });

                $.each(['id', 'for'], function (_, attr) {
                    var value = $el.attr(attr);
                    if (value) $el.attr(attr, value.replace(/Experiences_\d+__/, 'Experiences_' + index + '__'));
                });
            });
        });

        $emptyMessage.toggle($list.find('.experience-row').length === 0);
    }

    // Re-scan the form so jQuery validation knows about rows added at runtime
    function refreshValidation() {
        if ($.validator && $.validator.unobtrusive) {
            $form.removeData('validator').removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse($form);
        }
    }

    $('#addExperience').on('click', function () {
        $list.append($('#experienceTemplate').html());
        reindexRows();
        refreshValidation();
    });

    $list.on('click', '.remove-experience', function () {
        $(this).closest('.experience-row').remove();
        reindexRows();
        refreshValidation();
    });

    // End date must not be before start date
    $list.on('change', '.exp-start', function () {
        $(this).closest('.experience-row').find('.exp-end').attr('min', $(this).val());
    });

    $form.on('submit', function (e) {
        var valid = true;

        $list.find('.experience-row').each(function () {
            var start = $(this).find('.exp-start').val();
            var end = $(this).find('.exp-end').val();
            var $error = $(this).find('.date-error').text('');

            // yyyy-MM-dd strings can be compared directly
            if (start && end && end < start) {
                $error.text('End date cannot be earlier than start date.');
                valid = false;
            }
        });

        if (!valid) e.preventDefault();
    });

    reindexRows();
    if ($city.val()) {
        $city.trigger('change');
    }
});
