// Training Provider Autocomplete

var providerSearchInputs = document.querySelectorAll(
  ".app-provider-autocomplete"
);

if (providerSearchInputs.length > 0) {
  for (var a = 0; a < providerSearchInputs.length; a++) {
    var input = providerSearchInputs[a];
    var container = document.createElement("div");

    container.className = "das-autocomplete-wrap";
    input.parentNode.replaceChild(container, input);

    accessibleAutocomplete({
      element: container,
      id: input.id,
      name: input.name,
      defaultValue: input.value,
      displayMenu: "overlay",
      showNoOptionsFound: false,
      minLength: 2,
      source: providerArray,
      placeholder: input.placeholder,
      confirmOnBlur: false,
      autoselect: true,
    });
  }
}

// Select Field Autocomplete

var selectFields = document.querySelectorAll(".app-autocomplete");
if (selectFields.length > 0) {
  for (var s = 0; s < selectFields.length; s++) {
    accessibleAutocomplete.enhanceSelectElement({
      selectElement: selectFields[s],
      minLength: 2,
      autoselect: true,
      defaultValue: "",
      displayMenu: "overlay",
      placeholder: "",
      onConfirm: function (opt) {
        var txtInput = document.querySelector("#" + this.id);
        var searchString = opt || txtInput.value;
        var requestedOption = [].filter.call(
          this.selectElement.options,
          function (option) {
            return (option.textContent || option.innerText) === searchString;
          }
        )[0];
        if (requestedOption) {
          requestedOption.selected = true;
        } else {
          this.selectElement.selectedIndex = 0;
        }
      },
    });
  }
}

// Vacancy Autocomplete

var vacancyApiUrl,
  getVacancySuggestions = function (query, updateResults) {
    var xhr = new XMLHttpRequest();
    xhr.onreadystatechange = function () {
      if (xhr.readyState === 4) {
        var jsonResponse = JSON.parse(xhr.responseText);
        updateResults(jsonResponse);
      }
    };
    xhr.open("GET", vacancyApiUrl + "?term=" + query, true);
    xhr.send();
  };

var vacancySearchInputs = document.querySelectorAll(
  ".app-vacancy-autocomplete"
);

if (vacancySearchInputs.length > 0) {
  for (var v = 0; v < vacancySearchInputs.length; v++) {
    var searchInput = vacancySearchInputs[v];
    vacancyApiUrl = searchInput.dataset.apiurl;
    var searchInputContainer = document.createElement("div");

    searchInputContainer.className = "das-autocomplete-wrap";
    searchInput.parentNode.replaceChild(searchInputContainer, searchInput);

    accessibleAutocomplete({
      element: searchInputContainer,
      id: searchInput.id,
      name: searchInput.name,
      defaultValue: searchInput.value,
      displayMenu: "overlay",
      showNoOptionsFound: false,
      minLength: 2,
      source: getVacancySuggestions,
      placeholder: searchInput.placeholder,
      confirmOnBlur: false,
      autoselect: true,
    });
  }

  var autocompleteInputs = document.querySelectorAll(".autocomplete__input");
  if (autocompleteInputs.length > 0) {
    for (var i = 0; i < autocompleteInputs.length; i++) {
      var autocompleteInput = autocompleteInputs[i];
      autocompleteInput.setAttribute("autocomplete", "new-password");
    }
  }
}

// Select-all Checkboxes

function SelectAllCheckboxes(selectAllCheckboxes) {
  this.checkBoxesWrap = selectAllCheckboxes;
  this.checkBoxesWrap.classList.add("app-select-all-table");
  this.checkBoxes = this.checkBoxesWrap.querySelectorAll(
    'input[type="checkbox"]'
  );
  this.label =
    this.checkBoxesWrap.dataset.checkboxesSelectAllLabel || "Select all";
  for (var i = 0; i < this.checkBoxes.length; i++) {
    this.checkBoxes[i].addEventListener(
      "click",
      this.updateSelectAllCheckbox.bind(this)
    );
  }
  this.createSelectAll();
  this.updateSelectAllCheckbox();
}

SelectAllCheckboxes.prototype.updateSelectAllCheckbox = function () {
  var checkbox = this.selectAllCheckBox.querySelector("input");
  checkbox.checked = this.areAllTheCheckboxesChecked();
};

SelectAllCheckboxes.prototype.areAllTheCheckboxesChecked = function () {
  var noOfChecked = 0;
  for (var i = 0; i < this.checkBoxes.length; i++) {
    if (this.checkBoxes[i].checked) {
      noOfChecked++;
    }
  }
  return noOfChecked === this.checkBoxes.length;
};

SelectAllCheckboxes.prototype.createSelectAll = function () {
  var selectAllID = "app-checkbox-select-all";
  var divParent = document.createElement("div");
  divParent.className = "govuk-checkboxes--small";
  var div = document.createElement("div");
  div.className = "govuk-checkboxes__item app-checkboxes__select-all";
  var checkbox = document.createElement("input");
  checkbox.type = "checkbox";
  checkbox.className = "govuk-checkboxes__input";
  checkbox.id = selectAllID;
  checkbox.addEventListener("click", this.toggleCheckboxes.bind(this));
  var label = document.createElement("label");
  label.htmlFor = selectAllID;
  label.className = "govuk-label govuk-checkboxes__label";
  var span = document.createElement("span");
  span.className = "govuk-visually-hidden";
  span.innerText = this.label;
  var tableCell = this.checkBoxesWrap.querySelector(
    "[data-checkboxes-select-all-cell]"
  );

  label.appendChild(span);
  div.appendChild(checkbox);
  div.appendChild(label);
  divParent.appendChild(div);

  this.selectAllCheckBox = divParent;
  tableCell.insertBefore(this.selectAllCheckBox, tableCell.childNodes[0]);
};

SelectAllCheckboxes.prototype.toggleCheckboxes = function (e) {
  var selectAllChecked = e.target.checked;
  var checkboxes = this.checkBoxesWrap.querySelectorAll(
    'input[type="checkbox"]'
  );
  for (var i = 0; i < checkboxes.length; i++) {
    checkboxes[i].checked = selectAllChecked;
  }
};

var selectAllCheckboxes = document.querySelector(
  "[data-checkboxes-select-all]"
);
if (selectAllCheckboxes) {
  var selectAllFormControl = new SelectAllCheckboxes(selectAllCheckboxes);
}

// Legacy JavaScript from DAS
var sfa;
sfa = sfa || {};
//Floating menus
sfa.navigation = {
  elems: {
    userNav: $("nav#user-nav > ul"),
    levyNav: $("ul#global-nav-links"),
  },
  init: function () {
    this.setupMenus(this.elems.userNav);
    this.setupEvents(this.elems.userNav);
  },
  setupMenus: function (n) {
    n.find("ul").addClass("js-hidden").attr("aria-hidden", "true");
  },
  setupEvents: function (n) {
    var t = this;
    n.find("li.has-sub-menu > a").on("click", function (n) {
      var i = $(this);
      t.toggleMenu(i, i.next("ul"));
      n.stopPropagation();
      n.preventDefault();
    });
    n.find("li.has-sub-menu > ul > li > a").on("focusout", function () {
      var n = $(this);
      $(this).parent().is(":last-child") && t.toggleMenu(n, n.next("ul"));
    });
  },
  toggleMenu: function (n, t) {
    var i = n.parent();
    i.hasClass("open")
      ? (i.removeClass("open"),
        t.addClass("js-hidden").attr("aria-hidden", "true"))
      : (this.closeAllOpenMenus(),
        i.addClass("open"),
        t.removeClass("js-hidden").attr("aria-hidden", "false"));
  },
  closeAllOpenMenus: function () {
    this.elems.userNav
      .find("li.has-sub-menu.open")
      .removeClass("open")
      .find("ul")
      .addClass("js-hidden")
      .attr("aria-hidden", "true");
    this.elems.levyNav
      .find("li.open")
      .removeClass("open")
      .addClass("js-hidden")
      .attr("aria-hidden", "true");
  },
  linkSettings: function () {
    var n = $("a#link-settings"),
      t = this;
    this.toggleUserMenu();
    n.attr("aria-hidden", "false");
    n.on("click touchstart", function (n) {
      var i = $(this).attr("href");
      $(this).toggleClass("open");
      t.toggleUserMenu();
      n.preventDefault();
    });
  },
  toggleUserMenu: function () {
    var n = this.elems.userNav.parent();
    n.hasClass("close")
      ? n.removeClass("close").attr("aria-hidden", "false")
      : n.addClass("close").attr("aria-hidden", "true");
  },
};

//Legacy floating header script
$(window).scroll(function () {
  if ($(window).scrollTop() >= 110) {
    $(".floating-menu").addClass("fixed-header");
    $(".js-float").addClass("width-adjust");
  } else {
    $(".floating-menu").removeClass("fixed-header");
    $(".js-float").removeClass("width-adjust");
  }
});

/* -----------------------
    Cookie methods
    --------------
    Usage:
    Setting a cookie:
    CookieBanner.init('hobnob', 'tasty', { days: 30 });
    Reading a cookie:
    CookieBanner.init('hobnob');
    Deleting a cookie:
    CookieBanner.init('hobnob', null);
-------------------------- */
var CookieBanner = {
  init: function (name, value, options) {
    if (typeof value !== "undefined") {
      if (value === false || value === null) {
        return CookieBanner.setCookie(name, "", { days: -1 });
      } else {
        return CookieBanner.setCookie(name, value, options);
      }
    } else {
      return CookieBanner.getCookie(name);
    }
  },
  setCookie: function (name, value, options) {
    if (typeof options === "undefined") {
      options = {};
    }
    var cookieString = name + "=" + value + "; path=/";
    if (options.days) {
      var date = new Date();
      date.setTime(date.getTime() + options.days * 24 * 60 * 60 * 1000);
      cookieString = cookieString + "; expires=" + date.toGMTString();
    }
    if (document.location.protocol === "https:") {
      cookieString = cookieString + "; Secure";
    }
    document.cookie = cookieString;
  },
  getCookie: function (name) {
    var nameEQ = name + "=";
    var cookies = document.cookie.split(";");
    for (var i = 0, len = cookies.length; i < len; i++) {
      var cookie = cookies[i];
      while (cookie.charAt(0) === " ") {
        cookie = cookie.substring(1, cookie.length);
      }
      if (cookie.indexOf(nameEQ) === 0) {
        return decodeURIComponent(cookie.substring(nameEQ.length));
      }
    }
    return null;
  },
  addCookieMessage: function () {
    var message = document.querySelector(".js-cookie-banner");
    var hasCookieMessage =
      message && CookieBanner.init("seen_cookie_message") === null;

    if (hasCookieMessage) {
      message.style.display = "block";
      CookieBanner.init("seen_cookie_message", "yes", { days: 28 });
    }
  },
};

/* -----------------------
Character count behaviour
-------------------------- */
characterCount = function (element, count) {
  var $element = $(element);

  if (typeof count === "undefined") {
    var text = $element.val();
    count = text.length;
    count += (text.match(/\n/g) || []).length;
  }

  var maxLength = $element.attr("data-val-length-max"),
    absRemainder = Math.abs(maxLength - count),
    $maxLengthCountElement = $element
      .closest(".govuk-form-group")
      .find(".maxchar-count"),
    $maxLengthTextElement = $element
      .closest(".govuk-form-group")
      .find(".maxchar-text");

  if (maxLength) {
    $maxLengthCountElement.text(absRemainder);
  } else {
    $maxLengthCountElement.hide();
    return;
  }

  if (count > maxLength) {
    $maxLengthCountElement.parent().addClass("has-error");
    $maxLengthTextElement.text(
      absRemainder === 1
        ? " character over the limit"
        : " characters over the limit"
    );
  } else {
    $maxLengthCountElement.parent().removeClass("has-error");
    $maxLengthTextElement.text(
      absRemainder === 1 ? " character remaining" : " characters remaining"
    );
  }
};

$(".character-count").on("keyup", function () {
  characterCount(this);
});

$(".character-count").each(function () {
  characterCount(this);
});

/* Disable Are you sure for links */
$("a").on("click", function () {
  $("form").areYouSure({ silent: true });
});

/* Validation accessibility fix */
$(window).on("load", function (e) {
  // If there is an error summary, set focus to the summary
  if ($(".error-summary").length) {
    $(".error-summary").focus();
  }
});

function handleAnchorClicks() {
  if (document.documentElement.scrollIntoView) {
    var $menu = $("#floating-menu-holder .account-information");

    $(".summary-link").on("click", function (e) {
      var hash = $(this)[0].hash;
      var $element = $(hash);
      $element.focus();

      //if the element has a label scroll to that instead
      var $label = $("label[for='" + $element.attr("id") + "']");
      if ($label.length === 1) {
        $element = $label;
      }

      $element[0].scrollIntoView(true);

      if (history.pushState) {
        history.pushState(null, null, hash);
      } else {
        location.hash = hash;
      }

      //handle floating menu height (may or may not be completely visible in Viewport after initial scroll)
      setTimeout(function () {
        var visibleMenuHeight = inViewport($menu);
        var scrollY = $element.offset().top - visibleMenuHeight;
        window.scrollTo(0, scrollY);
      }, 100);

      e.preventDefault();
      return false;
    });
  }
}

function inViewport($el) {
  var elH = $el.outerHeight(),
    wH = $(window).height(),
    r = $el[0].getBoundingClientRect(),
    t = r.top,
    b = r.bottom;
  return Math.max(0, t > 0 ? Math.min(elH, wH - t) : Math.min(b, wH));
}

function initializeHtmlEditors() {
    tinymce.init({
    browser_spellcheck: true,
    element_format: "html",
    apply_source_formatting: true,
    menubar: false,
    plugins: "lists paste",
    selector: ".html-editor",
    statusbar: false,
    toolbar: "bullist",
    paste_as_text: true,
    content_style:
        '.mce-content-body {font-size:19px;font-family:"GDS Transport",arial,sans-serif}',
    setup: function (tinyMceEditor) {
        var textarea = tinyMceEditor.getElement();
      
        var syncCharacterCount = function () {
        tinyMceEditor.save();
        textarea.dispatchEvent(new Event("input", { bubbles: true }));
        textarea.dispatchEvent(new Event("keyup", { bubbles: true }));
        };

        tinyMceEditor.on("keyup", syncCharacterCount);
        tinyMceEditor.on("change", syncCharacterCount); // bullet-list button, paste, undo
        tinyMceEditor.on("focus", function (e) {
        tinyMceEditor.editorContainer.classList.add("editor-focus");
        });
        tinyMceEditor.on("blur", function (e) {
        tinyMceEditor.editorContainer.classList.remove("editor-focus");
        });
    },
    init_instance_callback: function (tinyMceEditor) {
        var textarea = tinyMceEditor.getElement();
        tinyMceEditor.save();
        textarea.dispatchEvent(new Event("input", { bubbles: true }));
        textarea.dispatchEvent(new Event("keyup", { bubbles: true }));
    },
    });

    // Wire up error summary links for all focusable targets
    document.querySelectorAll('a[data-focuses]').forEach(function (link) {
        link.addEventListener('click', function (e) {
            var targetId = this.getAttribute('data-focuses');
            var targetElement = document.getElementById(targetId);

            if (!targetElement) return;

            // Handle html-editor textareas replaced by TinyMCE
            if (targetElement.classList.contains('html-editor')) {
                e.preventDefault();
                var editor = tinymce.get(targetId);

                if (editor) {
                    editor.focus();
                    editor.getContainer().scrollIntoView({ behavior: 'smooth', block: 'center' });
                } else {
                    // TinyMCE not ready yet — fall back to polling
                    var attempts = 0;
                    var interval = setInterval(function () {
                        var ed = tinymce.get(targetId);
                        if (ed) {
                            clearInterval(interval);
                            ed.focus();
                            ed.getContainer().scrollIntoView({ behavior: 'smooth', block: 'center' });
                        } else if (++attempts > 10) {
                            clearInterval(interval);
                        }
                    }, 100);
                }
                return;
            }

            // Handle fieldsets — focus the first radio/checkbox input
            if (targetElement.tagName === 'FIELDSET') {
                e.preventDefault();
                var firstInput = targetElement.querySelector('input');
                if (firstInput) firstInput.focus();
                return;
            }

            // Handle govuk-form-group wrappers
            if (targetElement.classList.contains('govuk-form-group')) {
                e.preventDefault();
                var firstInput = targetElement.querySelector('input, select, textarea');
                if (firstInput) firstInput.focus();
            }
        });
    });
}

$(function () {
  // Dirty forms handling
  $("form").areYouSure();
  //handle anchor clicks to account for floating menu
  handleAnchorClicks();
});

var tableSort = function () {
  var getCellValue = function (tr, idx) {
    return tr.children[idx].innerText || tr.children[idx].textContent;
  };

  var comparer = (idx, asc) => (a, b) =>
    ((v1, v2) =>
      v1 !== "" && v2 !== "" && !isNaN(v1) && !isNaN(v2)
        ? v1 - v2
        : v1.toString().localeCompare(v2))(
      getCellValue(asc ? a : b, idx),
      getCellValue(asc ? b : a, idx)
    );

  var sortableTable = document.querySelector('[data-module="das-table-sort"]');
  var allSortLinks = sortableTable.querySelectorAll(
    ".govuk-table__header .govuk-link"
  );

  var handleClick = function (e) {
    e.preventDefault();

    var sortLink = e.target;
    var directionFromLink = sortLink.getAttribute("aria-sort");
    var directionToSort = "ascending";

    if (directionFromLink === "ascending") {
      directionToSort = "descending";
    }

    allSortLinks.forEach(function (link) {
      link.parentNode.classList.add("das-table--double-arrows");
      link.classList.remove("das-table__sort--asc", "das-table__sort--desc");
      link.removeAttribute("aria-sort");
    });

    if (directionToSort === "ascending") {
      sortLink.parentNode.classList.remove("das-table--double-arrows");
      sortLink.classList.add("das-table__sort--asc");
    } else {
      sortLink.parentNode.classList.remove("das-table--double-arrows");
      sortLink.classList.add("das-table__sort--desc");
    }

    sortLink.setAttribute("aria-sort", directionToSort);

    Array.from(
      sortableTable.querySelectorAll(".govuk-table__body .govuk-table__row")
    )
      .sort(
        comparer(
          Array.from(sortLink.parentNode.parentNode.children).indexOf(
            sortLink.parentNode
          ),
          directionToSort === "ascending"
        )
      )
      .forEach((tr) =>
        sortableTable.querySelector(".govuk-table__body").appendChild(tr)
      );
  };

  allSortLinks.forEach((link) => {
    link.addEventListener("click", handleClick);
  });

  allSortLinks[0].click();
};

if (document.querySelector('[data-module="das-table-sort"]')) {
  tableSort();
}

function tableClassDoubleArrowsToggle() {
  var sortableLinks = document.querySelectorAll(".das-table__sort");

  if (sortableLinks.length > 0) {
    for (var a = 0; a < sortableLinks.length; a++) {
      var sortableLink = sortableLinks[a];

      sortableLink.parentNode.classList.add("das-table--double-arrows");
    }
  }

  var sortableLinkAsc = document.querySelectorAll(".das-table__sort--asc");
  if (sortableLinkAsc.length > 0) {
    for (var a = 0; a < sortableLinkAsc.length; a++) {
      var sortableLinkA = sortableLinkAsc[a];

      sortableLinkA.parentNode.classList.remove("das-table--double-arrows");
    }
  }

  var sortableLinkDesc = document.querySelectorAll(".das-table__sort--desc");
  if (sortableLinkDesc.length > 0) {
    for (var a = 0; a < sortableLinkDesc.length; a++) {
      var sortableLinkD = sortableLinkDesc[a];

      sortableLinkD.parentNode.classList.remove("das-table--double-arrows");
    }
  }
}

tableClassDoubleArrowsToggle();

function SelectConditionalReveal(module) {
  this.module = module;
  this.panelClass = "app-select__panel";
  this.hiddenPanelClass = "app-select__panel--hidden";
  this.options = module.querySelectorAll("option");
  this.options.forEach((option) => {
    const targetId = option.getAttribute("data-aria-controls");
    if (!targetId) {
      return;
    }
    if (!document.getElementById(targetId)) {
      return;
    }
    option.setAttribute("aria-controls", targetId);
    option.removeAttribute("data-aria-controls");
  });
  this.syncAllConditionalReveals();
  this.module.addEventListener(
    "change",
    this.syncAllConditionalReveals.bind(this)
  );
}

SelectConditionalReveal.prototype.syncAllConditionalReveals = function () {
  const conditionalPanels = document.getElementsByClassName(this.panelClass);
  for (let panel of conditionalPanels) {
    panel.classList.add(this.hiddenPanelClass);
  }
  this.options.forEach((option) => {
    const targetId = option.getAttribute("aria-controls");
    if (targetId && option.selected) {
      document.getElementById(targetId).classList.remove(this.hiddenPanelClass);
    }
  });
};

const selects = document.querySelectorAll("[data-select-conditional-reveal]");
selects.forEach(function (select) {
  new SelectConditionalReveal(select);
});

const locationFilterSelect = document.getElementById("locationFilter");

if (locationFilterSelect) {
    locationFilterSelect.addEventListener("change", (e) => {
        const locationValue = e.target.value;
        const queryString = window.location.search;
        const params = new URLSearchParams(queryString);
        for (const key of [...params.keys()]) {
            if (key.toLowerCase() === "locationfilter") {
                params.delete(key);
            }
            if (key.toLowerCase() === "page") {
                params.delete(key);
            }
        }
        params.append("locationFilter", locationValue);
        params.append("page", 1);
        document.location.href = "?" + params.toString();
    });
}

function RadioConditionalReveal(radio, state) {
  this.hiddenClass = "govuk-radios__conditional--hidden"
  this.radio = radio
  this.targetState = state
  const targetId = this.targetState
      ? radio.getAttribute("data-radio-conditional-reveal")
      : radio.getAttribute("data-radio-conditional-hide") 
  if (!targetId)
  {
    return
  }
  
  this.target = document.getElementById(targetId);
  if (!this.target)
  {
    return
  }
  
  this.radio.setAttribute("aria-controls", targetId)
  this.radio.addEventListener("change", this.handleReveal.bind(this))
  this.handleReveal({ target: this.radio })

  this.radio.removeAttribute("data-radio-conditional-reveal");
  this.radio.removeAttribute("data-radio-conditional-state");
}

RadioConditionalReveal.prototype.handleReveal = function (event) {
  if (!event.target.checked) return
 
  if (this.targetState)
    this.target.classList.remove(this.hiddenClass);
  else
    this.target.classList.add(this.hiddenClass);
}

document.addEventListener("DOMContentLoaded", (event) => {
  const revealRadios = document.querySelectorAll("input[data-radio-conditional-reveal]");
  revealRadios.forEach(function (radio) {
    new RadioConditionalReveal(radio, true);
  });

  const hideRadios = document.querySelectorAll("input[data-radio-conditional-hide]");
  hideRadios.forEach(function (radio) {
    new RadioConditionalReveal(radio, false);
  });
});

const printLinks = document.querySelectorAll(
    ".faa-vacancy-actions__link--print"
);

if (printLinks.length > 0) {
    for (let i = 0; i < printLinks.length; i++) {
        printLinks[i].addEventListener("click", (e) => {
            e.preventDefault();
            window.print();
        });
    }
}

function initSortableGrid() {
    const grids = document.querySelectorAll("[data-sortable-grid]")
    for (const grid of grids) {
        const formName = grid.getAttribute("data-sortable-form")
        grid.removeAttribute("data-sortable-form")
        grid.removeAttribute("data-sortable-grid")
        const form = document.getElementById(formName)
        const buttons = grid.querySelectorAll("th button")
        for (const button of buttons) {
            button.setAttribute("form", formName)
            const sortColumn = button.getAttribute("data-sort-column")
            const nextSortOrder = button.getAttribute("data-sort-order")
            button.removeAttribute("data-sort-column")
            button.removeAttribute("data-sort-order")
            button.onclick = () => {
                form.querySelector("[name='SortColumn']").value = sortColumn
                form.querySelector("[name='SortOrder']").value = nextSortOrder
            };
        }
    }
}