/**
 *@author: Kamil Franek
 *@date: 23.09.2026
 *@brief: Script for scaling font based on starting size
 *@file: FontScaling.cs
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace HashTester
{

    public class FontScaling
    {
        //Only one scaler per form (a second one would scale everything twice and create twice as many fonts)
        private static readonly Dictionary<Form, FontScaling> instances = new Dictionary<Form, FontScaling>();

        private Form form;
        private Size baseFormSize;
        private Dictionary<Control, Font> baseFonts = new Dictionary<Control, Font>();
        private Dictionary<string, Font> fontCache = new Dictionary<string, Font>(); //Scaled fonts are shared and reused instead of creating new ones at every resize
        private EventHandler sizeChangedHandler;

        /// <summary>
        /// Constructor for script with Form, Constructor is needed
        /// </summary>
        /// <param name="form">What form to scale</param>
        public FontScaling(Form form)
        {
            this.form = form;
            baseFormSize = form.Size;
            form.AutoScaleMode = AutoScaleMode.None; //For correct font scaling

            FontScaling previous;
            if (instances.TryGetValue(form, out previous) && previous != this)
            {
                //The form already has a scaler: take over its original size and fonts and remove it
                baseFormSize = previous.baseFormSize;
                baseFonts = previous.baseFonts;
                fontCache = previous.fontCache;
                previous.Detach();
            }
            instances[form] = this;

            sizeChangedHandler = (s, e) => FontScaler();
            form.SizeChanged += sizeChangedHandler;
            form.Disposed += OnFormDisposed;
            // Save the original fonts for all controls
            SaveBaseFonts(form);
        }

        /// <summary>
        /// Stops this scaler from reacting to the form
        /// </summary>
        private void Detach()
        {
            if (sizeChangedHandler != null) form.SizeChanged -= sizeChangedHandler;
            form.Disposed -= OnFormDisposed;
            sizeChangedHandler = null;
            baseFonts = new Dictionary<Control, Font>();
            fontCache = new Dictionary<string, Font>();
        }

        /// <summary>
        /// Forgets the form and frees the scaled fonts (the controls are already disposed at this point)
        /// </summary>
        private void OnFormDisposed(object sender, EventArgs e)
        {
            FontScaling current;
            if (instances.TryGetValue(form, out current) && current == this) instances.Remove(form);
            foreach (Font font in fontCache.Values) font.Dispose();
            Detach();
        }

        /// <summary>
        /// Scales the scale of the font (call on every change)
        /// </summary>
        public void FontScaler()
        {
            if (form.WindowState == FormWindowState.Minimized) return; //The size of a minimized form is meaningless
            ScaleFontsRecursively(form, CurrentScale());
        }

        /// <summary>
        /// Current scale of the form compared to its starting size
        /// </summary>
        private float CurrentScale()
        {
            if (baseFormSize.Width <= 0 || baseFormSize.Height <= 0) return 1f;
            float scaleX = (float)form.Width / baseFormSize.Width;
            float scaleY = (float)form.Height / baseFormSize.Height;
            return Math.Min(scaleX, scaleY);
        }

        /// <summary>
        /// Saves first font size to the dictionary. Run on form creation
        /// </summary>
        /// <param name="control"></param>
        private void SaveBaseFonts(Control control)
        {
            if (control == null) return;

            if (!baseFonts.ContainsKey(control)) baseFonts[control] = control.Font;

            foreach (Control c in control.Controls)
            {
                SaveBaseFonts(c);
            }
        }

        /// <summary>
        /// Takes the original font of a control that is about to be thrown away (for example the old MenuStrip)
        /// </summary>
        public static Font TakeBaseFont(Form form, Control control)
        {
            FontScaling scaler;
            if (form == null || control == null || !instances.TryGetValue(form, out scaler)) return null;
            Font baseFont;
            if (!scaler.baseFonts.TryGetValue(control, out baseFont)) return null;
            scaler.baseFonts.Remove(control);
            return baseFont;
        }

        /// <summary>
        /// Adds a control that was created after the scaler (for example a recreated MenuStrip) and scales it to the current size
        /// </summary>
        public static void RegisterControl(Form form, Control control, Font baseFont)
        {
            FontScaling scaler;
            if (form == null || control == null || baseFont == null || !instances.TryGetValue(form, out scaler)) return;
            scaler.baseFonts[control] = baseFont;
            if (scaler.form.WindowState != FormWindowState.Minimized) scaler.ScaleFontsRecursively(control, scaler.CurrentScale());
        }

        /// <summary>
        /// Returns a (shared) font in the wanted size
        /// </summary>
        private Font GetScaledFont(Font baseFont, float scale)
        {
            if (Math.Abs(scale - 1f) < 0.001f) return baseFont; //The original size, the original font
            float newSize = (float)(Math.Round(baseFont.Size * scale * 4.0) / 4.0); //Quarter points, so only a few different fonts exist
            if (newSize < 1f) newSize = 1f;
            string key = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", baseFont.FontFamily.Name, (int)baseFont.Style, newSize);
            Font font;
            if (!fontCache.TryGetValue(key, out font))
            {
                font = new Font(baseFont.FontFamily, newSize, baseFont.Style);
                fontCache[key] = font;
            }
            return font;
        }

        /// <summary>
        /// Recursively sets up font, ignores comboBox
        /// </summary>
        /// <param name="control"></param>
        /// <param name="scale"></param>
        private void ScaleFontsRecursively(Control control, float scale)
        {
            if (control == null) return;
            if (control is ComboBox)
            {
                return; //Fuck comboBox scaling its ass on font bullshit
            }

            if (baseFonts.TryGetValue(control, out Font baseFont))
            {
                Font newFont = GetScaledFont(baseFont, scale);
                if (!ReferenceEquals(control.Font, newFont)) control.Font = newFont;
            }

            foreach (Control c in control.Controls)
            {
                ScaleFontsRecursively(c, scale);
            }
        }
    }
}
