using System.Net.NetworkInformation;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Labsoftware
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1403, 735);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion
    }
                          {patient.status
}
                        </ span >
                      </ td >
                    </ tr >
                  ))}
                </ tbody >
              </ table >
            </ div >
          </ div >

          {/* Right Panel */}
          < div className = "space-y-6" >
            {/* Quick Actions */}
            < div className = "bg-white rounded-3xl p-6 shadow-md" >
              < h2 className = "text-2xl font-semibold text-slate-800 mb-5" >
                Quick Actions
              </ h2 >

              < div className = "grid grid-cols-2 gap-4" >
                < button className = "bg-slate-100 hover:bg-slate-200 rounded-2xl py-4 font-medium" >
                  CBC Report
                </ button >

                < button className = "bg-slate-100 hover:bg-slate-200 rounded-2xl py-4 font-medium" >
                  HbA1c
                </ button >

                < button className = "bg-slate-100 hover:bg-slate-200 rounded-2xl py-4 font-medium" >
                  Print Bills
                </ button >

                < button className = "bg-slate-100 hover:bg-slate-200 rounded-2xl py-4 font-medium" >
                  Backup
                </ button >
              </ div >
            </ div >

            {/* Activity */}
            < div className = "bg-white rounded-3xl p-6 shadow-md" >
              < h2 className = "text-2xl font-semibold text-slate-800 mb-5" >
                Today Activity
              </ h2 >

              < div className = "space-y-4" >
                < div className = "flex items-center justify-between bg-slate-50 rounded-2xl p-4" >
                  < span > New Registrations </ span >
                  < span className = "font-bold" > 32 </ span >
                </ div >

                < div className = "flex items-center justify-between bg-slate-50 rounded-2xl p-4" >
                  < span > Reports Printed </ span >
                  < span className = "font-bold" > 51 </ span >
                </ div >

                < div className = "flex items-center justify-between bg-slate-50 rounded-2xl p-4" >
                  < span > Pending Payments </ span >
                  < span className = "font-bold" > 7 </ span >
                </ div >
              </ div >
            </ div >
          </ div >
        </ div >
      </ div >
    </ div >
  );
}
